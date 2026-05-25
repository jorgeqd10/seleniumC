#!/usr/bin/env python3
import xml.etree.ElementTree as ET
import html
import os

 
def generate_html(xml_file, output_file):
    if not os.path.exists(xml_file):
        print(f"ERROR: XML file not found: {xml_file}")
        return False
    try:
        tree = ET.parse(xml_file)
        root = tree.getroot()
    except Exception as e:
        print(f"ERROR parsing XML: {e}")
        return False
    test_cases = []
    total = 0
    failures = 0
    skipped = 0
    errors = 0  # Track errors separately from failures
    for testsuite in root.findall('.//testsuite'):
        total += int(testsuite.get('tests', 0))
        failures += int(testsuite.get('failures', 0))
        skipped += int(testsuite.get('skipped', 0))
        errors += int(testsuite.get('errors', 0))
        for testcase in testsuite.findall('testcase'):
            name = testcase.get('name', 'Unknown')
            classname = testcase.get('classname', '')
            full_name = f"{classname}.{name}" if classname else name
            # Clean up the name for display
            if 'Filter.' in full_name:
                full_name = full_name.split('Filter.')[-1]
            elif 'ConstituentLookUpPageSearch.' in full_name:
                full_name = full_name.split('ConstituentLookUpPageSearch.')[-1]
            elif 'MainPageWidgetSearch.' in full_name:
                full_name = full_name.split('MainPageWidgetSearch.')[-1]
            failure = testcase.find('failure')
            error = testcase.find('error')
            skipped_elem = testcase.find('skipped')
            # Safe handling of None elements - this prevents the AttributeError
            if failure is not None:
                status = 'FAILED'
                # Check if failure has 'message' attribute or text content
                error_msg = failure.get('message', '')
                if not error_msg and failure.text:
                    error_msg = failure.text
                if not error_msg:
                    error_msg = 'Test failed (no message provided)'
                error_msg = html.escape(error_msg[:200])
            elif error is not None:
                status = 'ERROR'
                error_msg = error.get('message', '')
                if not error_msg and error.text:
                    error_msg = error.text
                if not error_msg:
                    error_msg = 'Test error (no message provided)'
                error_msg = html.escape(error_msg[:200])
            elif skipped_elem is not None:
                status = 'SKIPPED'
                error_msg = ''
            else:
                status = 'PASSED'
                error_msg = ''
            test_cases.append({'name': full_name, 'status': status, 'error_msg': error_msg})
    # Ensure totals are correct
    total_failures = failures + errors
    passed = total - total_failures - skipped
    # Simple HTML with text summary at the top
    html_content = f'''<!DOCTYPE html>
<html>
<head>
<meta charset="UTF-8">
<title>Raffle UI Tests Report</title>
<style>
    body {{ font-family: Arial, sans-serif; margin: 20px; background-color: #f0f0f0; }}
    .container {{ max-width: 1300px; margin: 0 auto; background: white; padding: 20px; border-radius: 8px; }}
    h1 {{ color: #333; border-bottom: 2px solid #4CAF50; padding-bottom: 10px; }}
    .summary-text {{ 
        background: #e3f2fd; 
        padding: 15px; 
        border-radius: 8px; 
        margin: 20px 0;
        font-size: 16px;
        border-left: 4px solid #2196F3;
    }}
    .summary-text strong {{ color: #1976D2; }}
    .passed-count {{ color: #4CAF50; font-weight: bold; }}
    .failed-count {{ color: #f44336; font-weight: bold; }}
    .skipped-count {{ color: #FF9800; font-weight: bold; }}
    table {{ width: 100%; border-collapse: collapse; margin-top: 20px; }}
    th, td {{ border: 1px solid #ddd; padding: 10px; text-align: left; vertical-align: top; }}
    th {{ background-color: #4CAF50; color: white; }}
    tr:nth-child(even) {{ background-color: #f9f9f9; }}
    .status-passed {{ color: #4CAF50; font-weight: bold; }}
    .status-failed {{ color: #f44336; font-weight: bold; }}
    .status-error {{ color: #9C27B0; font-weight: bold; }}
    .status-skipped {{ color: #FF9800; font-weight: bold; }}
    .error-message {{ font-family: monospace; font-size: 11px; background: #ffeeee; padding: 5px; border-radius: 3px; }}
</style>
</head>
<body>
<div class="container">
<h1>🧪 Raffle UI Tests Report</h1>
<p><strong>Build Status:</strong> UNSTABLE (some tests failed or had errors)</p>
 
<div class="summary-text">
<strong>📊 Test Execution Summary</strong><br>
Total Scripts: <strong>{total}</strong> | 
<span class="passed-count">✅ Passed: {passed}</span> | 
<span class="failed-count">❌ Failed: {total_failures}</span> | 
<span class="skipped-count">⚠️ Skipped: {skipped}</span>
</div>
 
<h2>📋 Test Results</h2>
<table>
<thead>
<tr>
<th style="width: 50%">Test Name</th>
<th style="width: 15%">Status</th>
<th style="width: 35%">Error Message</th>
</tr>
</thead>
<tbody>
'''
    for tc in test_cases:
        if tc['status'] == 'PASSED':
            status_html = f'<span class="status-passed">✅ {tc["status"]}</span>'
            error_html = '-'
        elif tc['status'] == 'FAILED':
            status_html = f'<span class="status-failed">❌ {tc["status"]}</span>'
            error_html = f'<div class="error-message">{tc["error_msg"]}</div>' if tc['error_msg'] else '<div class="error-message">Test failed - no details available</div>'
        elif tc['status'] == 'ERROR':
            status_html = f'<span class="status-error">⚠️ {tc["status"]}</span>'
            error_html = f'<div class="error-message">{tc["error_msg"]}</div>' if tc['error_msg'] else '<div class="error-message">Test error - check logs</div>'
        else:
            status_html = f'<span class="status-skipped">⚠️ {tc["status"]}</span>'
            error_html = '-'
        html_content += f'''
<tr>
<td style="font-family: monospace; font-size: 12px;">{html.escape(tc['name'])}</td>
<td style="text-align: center;">{status_html}</td>
<td>{error_html}</td>
</tr>
'''
    html_content += '''
</tbody>
</table>
<p style="margin-top: 20px; color: #666; font-size: 12px;">Generated by Jenkins Pipeline | AllTests.xml</p>
</div>
</body>
</html>'''
    try:
        with open(output_file, 'w', encoding='utf-8') as f:
            f.write(html_content)
        print(f"✅ HTML report generated: {output_file}")
        print(f"   Total: {total}, Passed: {passed}, Failed: {total_failures}, Skipped: {skipped}")
        return True
    except Exception as e:
        print(f"ERROR writing HTML file: {e}")
        return False
 
if __name__ == "__main__":
    # Always execute, even if there are errors
    try:
        success = generate_html("src/Tests/AllTests.xml", "src/Tests/test-report.html")
        if not success:
            print("⚠️ HTML report generation had issues but continuing")
            # Create a minimal report if generation failed
            with open("src/Tests/test-report.html", "w") as f:
                f.write("""<!DOCTYPE html>
<html>
<head><title>Test Report Error</title></head>
<body>
<h1>Test Report Generation Failed</h1>
<p>Please check the AllTests.xml file for detailed results.</p>
<p>Build Status: UNSTABLE</p>
</body>
</html>""")
            print("✅ Created minimal fallback HTML report")
    except Exception as e:
        print(f"❌ Critical error: {e}")
        # Don't fail, just log the error
        pass