using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace UiTests.PageObjectModels.Main
{
    public class CreditCardPurchasePageObject : PageObjectBase
    {
        public CreditCardPurchasePageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement SelectTicketSource => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectTicketSource"));
        private IWebElement InputZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputZipCode"));
        private IWebElement InputPurchaseDate => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputPurchaseDate"));
        private IWebElement SelectMailerType => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectMailerType"));
        private IWebElement ButtonTicketAmount(string amount)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonTicketAmount").Replace("TOKEN_TICKET_AMOUNT", amount));
        private IWebElement SelectTicketAmount => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectTicketAmount"));
        private IWebElement InputPhoneNumber => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputPhoneNumber"));
        private IWebElement ButtonNewConstituent => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonNewConstituent"));
        public bool ButtonNewConstituentDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonNewConstituent"), timeoutMs: 3_000);
        private IWebElement SelectPrefix => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectPrefix"));
        private IWebElement InputFirstName => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputFirstName"));
        private IWebElement InputLastName => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputLastName"));
        private IWebElement SelectSuffix => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectSuffix"));
        private IWebElement InputEmail => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputEmail"));
        private IWebElement InputStreetAddress => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputStreetAddress"));
        private IWebElement InputCity => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputCity"));
        private IWebElement SelectState => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectState"));
        private IWebElement InputContactZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputContactZipCode"));
        private IWebElement InputCardNumber => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputCardNumber"));
        private IWebElement SelectExpirationMonth => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectExpirationMonth"));
        private IWebElement SelectExpirationYear => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectExpirationYear"));
        private IWebElement InputCheckboxAdditionalDonation => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputCheckboxAdditionalDonation"));
        private IWebElement InputDonationAmount => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:InputDonationAmount"));
        private IWebElement ButtonPurchase => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonPurchase"));
        private IWebElement ButtonCCPurchase => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonCCPurchase"));
        private IWebElement PopUpButtonEndTransaction => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:PopUpButtonEndTransaction"));
        private IWebElement PopUpButtonResumeTransaction => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:PopUpButtonResumeTransaction"));
        private IWebElement PopUpButtonYes => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:PopUpButtonYes"));
        private IWebElement ButtonFixZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:ButtonFixZipCode"));
        private IWebElement SelectTaskType => WebDriver.FindElement(XPathConfig.GetValue("Main:CreditCardPurchase:SelectTaskType"));

        public void SelectTicketSourceSelectByText(string text)
        {
            new SelectElement(SelectTicketSource).SelectByText(text);
        }

        public void InputZipCodeEnter(string text)
        {
            InputZipCode.SendTextWithClear(text);
        }

        public void InputPurchaseDateEnter(string date)
        {
            InputPurchaseDate.SendDate(DateTime.Parse(date));
        }

        public void SelectMailerTypeByText(string text)
        {
            new SelectElement(SelectMailerType).SelectByText(text);
        }

        public void ButtonTicketAmountClick(string amount)
        {
            ButtonTicketAmount(amount).ClickManaged();
        }

        public void SelectTicketAmountSelectByText(string amount)
        {
            new SelectElement(SelectTicketAmount).SelectByText(amount);
        }

        public void InputPhoneNumberEnter(string phoneNumber)
        {
            InputPhoneNumber.SendTextWithClear(phoneNumber);
        }

        public void ButtonNewConstituentClick()
        {
            ButtonNewConstituent.ClickManaged();
        }

        public void SelectPrefixByText(string prefix)
        {
            new SelectElement(SelectPrefix).SelectByText(prefix);
        }

        public void InputFirstNameEnter(string firstName)
        {
            InputFirstName.SendTextWithClear(firstName);
        }

        public void InputLastNameEnter(string lastName)
        {
            InputLastName.SendTextWithClear(lastName);
        }

        public void SelectSuffixByText(string suffix)
        {
            new SelectElement(SelectSuffix).SelectByText(suffix);
        }

        public void InputEmailEnter(string email)
        {
            InputEmail.SendTextWithClear(email);
        }

        public void InputStreetAddressEnter(string streetAddress)
        {
            InputStreetAddress.SendTextWithClear(streetAddress);
        }

        public void InputCityEnter(string city)
        {
            InputCity.SendTextWithClear(city);
        }

        public void SelectStateByText(string state)
        {
            new SelectElement(SelectState).SelectByText(state);
        }

        public void InputContactZipCodeEnter(string contactZipCode)
        {
            InputContactZipCode.SendTextWithClear(contactZipCode);
        }

        public void InputCardNumberEnter(string cardNumber)
        {
            Thread.Sleep(300);
            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().Frame("epa-form");
            InputCardNumber.ScrollIntoView();
            InputCardNumber.SendKeys(Keys.LeftControl + 'a');
            InputCardNumber.SendKeys(Keys.Backspace);

            foreach (var section in Enumerable.Range(0, 4).Select(x => cardNumber.Substring(x * 4, 4)))
            {
                Thread.Sleep(50);
                InputCardNumber.SendKeys(section);
            }

            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().ParentFrame();
        }

        public void SelectExpirationMonthByText(string expirationMonth)
        {
            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().Frame("epa-form");
            new SelectElement(SelectExpirationMonth).SelectByText(expirationMonth);
            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().ParentFrame();
        }

        public void SelectExpirationYearByText(string expirationYear)
        {
            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().Frame("epa-form");
            new SelectElement(SelectExpirationYear).SelectByText(expirationYear);
            DriverProvider.GetActiveDriver().GetDriver().SwitchTo().ParentFrame();
        }

        public void InputCheckboxAdditionalDonationSet(bool check)
        {
            InputCheckboxAdditionalDonation.SetCheckDataCheckedAttributeElement(check);
        }

        public void InputDonationAmountEnter(string donationAmount)
        {
            InputDonationAmount.SendTextWithClear(donationAmount);
        }

        public void ButtonPurchaseClick()
        {
            ButtonPurchase.ClickManaged();
        }

        public void PopUpButtonEndTransactionClick()
        {
            PopUpButtonEndTransaction.ClickManaged();
        }

        public void PopUpButtonResumeTransactionClick()
        {
            PopUpButtonResumeTransaction.ClickManaged();
        }

        public void PopUpButtonYesClick()
        {
            PopUpButtonYes.ClickManaged();
        }

        public List<string> SelectOptionsGet(string fieldName)
        {
            try
            {
                var selectElement = fieldName switch
                {
                    "TicketSource" => SelectTicketSource,
                    "Prefix" => SelectPrefix,
                    "Suffix" => SelectSuffix,
                    "State" => SelectState,
                    "MailerType" => SelectMailerType,
                    "TicketAmount" => SelectTicketAmount,
                    "ExpirationMonth" => SelectExpirationMonth,
                    "ExpirationYear" => SelectExpirationYear,
                    _ => throw new ArgumentException($"Field '{fieldName}' is not supported. Supported fields: TicketSource, Prefix, Suffix, State, MailerType, TicketAmount, ExpirationMonth, ExpirationYear")
                };
                var select = new SelectElement(selectElement);
                return select.Options
                    .Where(option => !string.IsNullOrWhiteSpace(option.Text))
                    .Select(option => option.Text.Trim())
                    .ToList();
            }
            catch (Exception ex)
            {
                TestOutputHelper.WriteLine($"Error getting options for {fieldName}: {ex.Message}");
                throw;
            }
        }

        public string WebElementGetValue(string fieldName)
        {
            try
            {
                var webElement = fieldName switch
                {
                    // Input fields
                    "ZipCode" => InputZipCode,
                    "PurchaseDate" => InputPurchaseDate,
                    "PhoneNumber" => InputPhoneNumber,
                    "FirstName" => InputFirstName,
                    "LastName" => InputLastName,
                    "Email" => InputEmail,
                    "StreetAddress" => InputStreetAddress,
                    "City" => InputCity,
                    "ContactZipCode" => InputContactZipCode,
                    "CardNumber" => InputCardNumber,
                    "DonationAmount" => InputDonationAmount,
                    // Select fields
                    "State" => SelectState,
                    "Prefix" => SelectPrefix,
                    "Suffix" => SelectSuffix,
                    "MailerType" => SelectMailerType,
                    "TicketAmount" => SelectTicketAmount,
                    "ExpirationMonth" => SelectExpirationMonth,
                    "ExpirationYear" => SelectExpirationYear,
                    _ => throw new ArgumentException($"Field '{fieldName}' is not supported.")
                };

                if (webElement.TagName.Equals("select", StringComparison.OrdinalIgnoreCase))
                {
                    var selectElement = new SelectElement(webElement);
                    var selectedOption = selectElement.SelectedOption;
                    return selectedOption?.Text.Trim() ?? string.Empty;
                }
                else
                {
                    return webElement.GetAttribute("value") ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                TestOutputHelper.WriteLine($"Error getting value for field: {fieldName}. Exception: {ex.Message}");
                return string.Empty;
            }
        }

        public void EnterStreetAddressAndSelectFirstSuggestion(string addressText)
        {
            try
            {
                TestOutputHelper.WriteLine($"Entering street address: '{addressText}' and selecting first suggestion");
                InputStreetAddress.SendTextWithClear(addressText);
                WebDriverWait wait = new WebDriverWait(WebDriver, TimeSpan.FromSeconds(5));
                wait.Until(driver => driver.FindElements(By.CssSelector(".pac-item")).Count > 0);
                Thread.Sleep(500);
                InputStreetAddress.SendKeys(Keys.Down);
                Thread.Sleep(500);
                InputStreetAddress.SendKeys(Keys.Tab);
                TestOutputHelper.WriteLine("✓ First suggestion selected successfully");
                Thread.Sleep(500);
            }
            catch (WebDriverTimeoutException)
            {
                TestOutputHelper.WriteLine("Timeout waiting for address suggestions to appear");
                throw;
            }
            catch (Exception ex)
            {
                TestOutputHelper.WriteLine($"Error selecting address suggestion: {ex.Message}");
                throw;
            }
        }

        public void SelectRadioButtonByText(string text)
        {
            TestOutputHelper.WriteLine($"Selecting radio button with text: {text}");
            string xpath = $"//span[contains(@class,'chakra-radio')]/following::span[text()='{text}']";
            var radioLabel = WebDriver.FindElement(By.XPath(xpath));
            radioLabel.ClickManaged();
            TestOutputHelper.WriteLine($"✓ Radio button with text '{text}' selected");
        }

        public void ButtonFixZipCodeClick()
        {
            ButtonFixZipCode.ClickManaged();
        }

        public void ButtonCCPurchaseClick()
        {
            ButtonCCPurchase.ClickManaged();
        }

        public List<string> GetWebListOptions(string fieldName)
        {
            try
            {
                var selectElement = fieldName switch
                {
                    "TicketSource" => SelectTicketSource,
                    "Prefix" => SelectPrefix,
                    "Suffix" => SelectSuffix,
                    "State" => SelectState,
                    "MailerType" => SelectMailerType,
                    "TicketAmount" => SelectTicketAmount,
                    "ExpirationMonth" => SelectExpirationMonth,
                    "ExpirationYear" => SelectExpirationYear,
                    "TaskType" => SelectTaskType,
                    _ => throw new ArgumentException($"Field '{fieldName}' is not supported. Supported fields: TicketSource, Prefix, Suffix, State, MailerType, TicketAmount, ExpirationMonth, ExpirationYear, TaskType")
                };
                var select = new SelectElement(selectElement);
                return select.Options
                    .Where(option => !string.IsNullOrWhiteSpace(option.Text))
                    .Select(option => option.Text.Trim())
                    .ToList();
            }
            catch (Exception ex)
            {
                TestOutputHelper.WriteLine($"Error getting options for {fieldName}: {ex.Message}");
                throw;
            }
        }
    }
}
