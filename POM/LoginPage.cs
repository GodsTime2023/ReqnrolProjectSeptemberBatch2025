namespace ReqnrolProjectSeptemberBatch2025.POM
{
    public class LoginPage
    {
        IWebDriver driver;
        public LoginPage(IWebDriver dri)
        {
            driver = dri;   
        }

        //Identify locators
        IWebElement password => driver.CaptureElementByName("password");
        IWebElement username => driver.CaptureElementById("user-name");
        IWebElement loginbutton => driver.CaptureElementByName("login-button");

        //Create method that uses the locator
        public void NavigateToPage(string url) => 
            driver.Navigate().GoToUrl(url);

        public void EnterCreds(string user, string pass, WebDriverWait wait)
        {
            driver.WaitFor(username);
            username.SendKeys(user);
            password.SendKeys(pass);
            loginbutton.Click();
        }
    }
}
