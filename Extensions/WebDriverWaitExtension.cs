namespace ReqnrolProjectSeptemberBatch2025.Extensions
{
    public static class WebDriverWaitExtension
    {
        public static WebDriverWait WaitFor(this IWebDriver driver, IWebElement condition, int time = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(time));
            wait.Until(x => condition);
            return wait;
        }
    }
}
