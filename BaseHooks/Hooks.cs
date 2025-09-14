using OpenQA.Selenium.Edge;
using Reqnroll;

namespace ReqnrolProjectSeptemberBatch2025.BaseHooks
{
    [Binding]
    public class Hooks
    {
        public IWebDriver driver;
        //Context Injection
        //ScenarioContext
        ScenarioContext context;
        //IObjectContainer
        //IcontextManager
        public Hooks(ScenarioContext context) //Constructor - public Hooks
        {
            this.context = context;
        }

        [BeforeScenario()]
        public void FirstBeforeScenario()
        {
            //Initializer
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            context.Add("mydriver", driver);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            //Shutdown the browser
            driver.Quit();
        }
    }
}