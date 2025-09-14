using FluentAssertions;
using OpenQA.Selenium.Support.UI;
using ReqnrolProjectSeptemberBatch2025.Models;
using SeleniumExtras.WaitHelpers;

namespace ReqnrolProjectSeptemberBatch2025.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions 
    {
        //TODO: Read url from json - 
        //POM
        //Extension methods
        //DataTransformation
        //GIT
        //CI/CD

        WebDriverWait wait;
        IWebDriver driver;
        public LoginStepDefinitions(ScenarioContext context) //Constructor
        {
            driver = context.Get<IWebDriver>("mydriver")!;
        }

        [Given("user is on login page")]
        public void GivenUserIsOnLoginPage()
        {
            driver.Navigate().GoToUrl(Env.SauceDemoUrl);
        }

        [When("enters username and password")]
        public void WhenEntersUsernameAndPassword()
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            //var username = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("user-name")));
            var username = wait.Until(_ => _.FindElement(By.Id("user-name")));
            username.SendKeys("standard_user");

            var password = driver.FindElement(By.Name("password"));
            password.SendKeys("secret_sauce");

            var loginbutton = driver.FindElement(By.Name("login-button"));
            loginbutton.Click();
        }

        [Then("user should be logged in")]
        public void ThenUserIsShouldBeLoggedIn()
        {
            wait.Until(
                ExpectedConditions.ElementIsVisible(
                By.XPath("//span[@data-test='title']")));

            
            var productName = driver.FindElement(By.XPath("//span[@data-test='title']")).Text;
            productName.Should().Be("Products"); //Fluent assertion

            Assert.That(productName, Is.EqualTo("Products")); //Nunit assertion
        }

        [Then("the total product count {int}")]
        public void ThenTheTotalProductCount(int expectedProductCount)
        {
            var actualProductCount = driver.FindElements(
                By.XPath("//div[@data-test='inventory-list']/div"))
                .Count();

            Assert.That(actualProductCount, Is.EqualTo(expectedProductCount));  
        }

        [When("user add product {string} to basket")]
        public void WhenUserAddProductToBasket(string productName)
        {
            var productToAdd =
                driver.FindElement(By.XPath("" +
                $"(//div[@data-test='inventory-item-name'][.='{productName}']//following::div//following::div/button)[1]"));
            productToAdd.Click();
        }

        [Then("product count is {int}")]
        public void ThenProductCountIs(int expectedCount)
        {
            var actualbasketCount = 
                driver.FindElement(By.XPath("//a[@data-test='shopping-cart-link']/span")).Text;
            Assert.That(int.Parse(actualbasketCount), Is.EqualTo(expectedCount));
        }

        [When("user adds the following products")]
        public void WhenUserAddsTheFollowingProducts(DataTable dataTable)
        {
            var tableData = dataTable.CreateSet<products>();
            foreach (var prod in tableData)
            {
                var productToAdd =
                driver.FindElement(
                    By.XPath($"(//div[@data-test='inventory-item-name'][.='{prod.productName}']//following::div//following::div/button)[1]"));
                productToAdd.Click();
            }
        }

        [Then("user add the following amount of products")]
        public void ThenUserAddTheFollowingAmountOfProducts(DataTable dataTable)
        {
            int count = 2;
            var tableData = dataTable.CreateInstance<Datas>();
            for (int i = 0; i < count; i++)
            {
                var productToAdd =
                driver.FindElement(
                    By.XPath($"(//div[@data-test='inventory-item-name'][.='{
                        (i == 0 ? tableData.product1 : tableData.product2)
                        }']//following::div//following::div/button)[1]"));
                productToAdd.Click();
            }
        }
    }
}