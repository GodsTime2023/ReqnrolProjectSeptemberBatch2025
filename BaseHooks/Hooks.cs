namespace ReqnrolProjectSeptemberBatch2025.BaseHooks
{
    [Binding]
    public class Hooks : DriverContext
    {
        ScenarioContext context;
        public Hooks(ScenarioContext context) 
        {
            this.context = context;
        }

        [BeforeScenario()]
        public void FirstBeforeScenario() 
        {
            EdgeOptions option = new EdgeOptions();
            option.AddArgument("--start-maximized");
            driver = new EdgeDriver(option);
            context.Add("mydriver", driver);
        }

        [AfterScenario]
        public void AfterScenario() 
        {
            driver.Quit();
        }
    }
}