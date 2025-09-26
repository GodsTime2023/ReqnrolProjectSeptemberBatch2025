namespace ReqnrolProjectSeptemberBatch2025.Extensions
{
    public static class WebElementExtensions
    {
        public static IWebElement CaptureElementById(this IWebDriver driver, string id) 
            => driver.FindElement(By.Id(id));
        public static IWebElement CaptureElementByName(this IWebDriver driver, string name)
            => driver.FindElement(By.Name(name));
        public static IWebElement CaptureElementByXpath(this IWebDriver driver, string xpath)
            => driver.FindElement(By.XPath(xpath));
        public static ReadOnlyCollection<IWebElement> CaptureElementsByXpath(this IWebDriver driver, string xpath)
            => driver.FindElements(By.XPath(xpath));
        public static IWebElement CaptureElementByCss(this IWebDriver driver, string css)
            => driver.FindElement(By.CssSelector(css));
    }
}
