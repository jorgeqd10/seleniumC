using System.Runtime.CompilerServices;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using UiTests.Common.Utils;
using UiTests.Infrastructure.Selenium.Extensions.Models;

namespace UiTests.Infrastructure.Selenium.Extensions
{
    public static class WebElementExtensions
    {
        private const int FindElementPollingTimeoutMs = 20000;
        private const int FindElementPollingIntervalMs = 100;

        private const int DefaultElementTransientStateRetryPollingTimeoutMs = 10000;
        private const int DefaultElementTransientStateRetryPollingIntervalMs = 100;

        private static readonly ConditionalWeakTable<IWebElement, StringObject> _xpath = new ConditionalWeakTable<IWebElement, StringObject>();

        public enum ScrollDirection
        {
            Up,
            Down,
        }

        private class StringObject
        {
            public string Value;
        }

        public static string GetXpath(this IWebElement element)
        {
            return _xpath.GetOrCreateValue(element).Value;
        }

        public static void SetXpath(this IWebElement element, string xpath)
        {
            _xpath.GetOrCreateValue(element).Value = xpath;
        }

        public static IWebElement FindElement(this IWebElement element, string xpath)
        {
            IWebElement result = null!;

            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        result = element.FindElement(By.XPath(xpath));
                        result.SetXpath(xpath);
                    }
                    catch
                    {
                        result = null;
                    }

                    return result;
                },
                (result) => result != null,
                FindElementPollingTimeoutMs,
                FindElementPollingIntervalMs);

            if (!pollingResult)
            {
                throw new Exception("Polling failed");
            }

            return result;
        }

        private static TransientWebElementActionResult TransientWebElementAction(IWebElement element, Action<IWebElement> action)
        {
            TransientWebElementActionResult result;
            Exception exception = null;

            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        action(element);
                        return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        string xpath = element.GetXpath();
                        try
                        {
                            element = ((IWrapsDriver)element).WrappedDriver.FindElement(By.XPath(xpath));
                            element.SetXpath(xpath);
                        }
                        catch
                        {
                            // Returning false to avoid catching exception in catch block again in case of click failure
                            return false;
                        }

                        return false;
                    }
                    catch (Exception ex) when (
                        (ex is ElementClickInterceptedException)
                        || (ex is StaleElementReferenceException)
                        || (ex is ElementNotInteractableException))
                    {
                        exception = ex;
                        return false;
                    }
                },
                (transientActionResult) => transientActionResult == true,
                DefaultElementTransientStateRetryPollingTimeoutMs,
                DefaultElementTransientStateRetryPollingIntervalMs);

            if (!pollingResult)
            {
                result = new TransientWebElementActionResult()
                {
                    IsSuccess = false,
                    ErrorMessage = $"Transient action failed, last exception info: {(exception != null ? exception : "no exception (null)")}",
                };
            }
            else
            {
                result = new TransientWebElementActionResult()
                {
                    IsSuccess = true,
                };
            }

            return result;
        }

        public static IWebElement ScrollIntoView(this IWebElement element)
        {
            IJavaScriptExecutor jse = (IJavaScriptExecutor)((IWrapsDriver)element).WrappedDriver;

            var scrollResult = TransientWebElementAction(
                    element,
                    (webElement) =>
                    {
                        jse.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", webElement);
                    });

            if (!scrollResult.IsSuccess)
            {
                throw new Exception(scrollResult.ErrorMessage);
            }

            return element;
        }

        public static IWebElement ClickManaged(this IWebElement element, bool scrollToElement = true)
        {
            if (scrollToElement)
            {
                element.ScrollIntoView();
            }

            var clickResult = TransientWebElementAction(
                element,
                (webElement) =>
                {
                    webElement.Click();
                });

            if (!clickResult.IsSuccess)
            {
                throw new Exception(clickResult.ErrorMessage);
            }

            return element;
        }

        public static IWebElement RightClickManaged(this IWebElement element)
        {
            var rightClickResult = TransientWebElementAction(
                element,
                (webElement) =>
                {
                    var driver = ((IWrapsDriver)element).WrappedDriver;
                    Actions actions = new Actions(driver);
                    actions.ContextClick(element).Perform();
                });

            if (!rightClickResult.IsSuccess)
            {
                throw new Exception(rightClickResult.ErrorMessage);
            }

            return element;
        }

        public static IWebElement ClickWithScroll(this IWebElement element, ScrollDirection? scrollDirection = null)
        {
            element.ScrollIntoView().ClickManaged();
            return element;
        }

        public static IWebElement SendTextWithClear(this IWebElement element, string text)
        {
            element.ScrollIntoView();
            element.SendKeys(Keys.LeftControl + 'a');
            element.SendKeys(Keys.Backspace);
            element.SendKeys(text);
            return element;
        }

        public static IWebElement SendDate(this IWebElement element, DateTime date)
        {
            element.ScrollIntoView();
            element.SendKeys($"{Keys.Left}{Keys.Left}{Keys.Left}");
            element.SendKeys(date.ToString("MM/dd/yyyy"));
            return element;
        }

        public static IWebElement SetSelectCheck(this IWebElement element, bool check)
        {
            if (element.Selected != check)
            {
                element.ClickManaged();
            }

            return element;
        }

        public static IWebElement SetCheckDataCheckedAttributeElement(this IWebElement element, bool check)
        {
            element.ScrollIntoView();

            bool isChecked = element.GetAttribute("data-checked") != null;
            if (isChecked != check)
            {
                element.ClickManaged();
            }

            return element;
        }
    }
}
