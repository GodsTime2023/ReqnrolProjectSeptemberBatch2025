namespace ReqnrolProjectSeptemberBatch2025.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions 
    {
        WebDriverWait wait;
        IWebDriver driver;
        GetDataFromJson getDataFromJson;
        LoginPage loginPage;
        ProductPage productPage;
        public LoginStepDefinitions(ScenarioContext context) //Constructor
        {
            driver = context.Get<IWebDriver>("mydriver")!;
            getDataFromJson = new GetDataFromJson();
            loginPage = new LoginPage(driver);
            productPage = new ProductPage(driver);
        }

        [Given("user is on login page")]
        public void GivenUserIsOnLoginPage()
        {
            loginPage.NavigateToPage(getDataFromJson.GetSauceLabUrl);
        }

        [When("enters username {string} and password {string}")]
        public void WhenEntersUsernameAndPassword(string user, string pass)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            loginPage.EnterCreds(user, pass, wait);
        }

        [Then("user should be logged in and text {string} is displayed")]
        public void ThenUserIsShouldBeLoggedIn(string text)
        {
            var productName = productPage.GetProductNameText(wait);
            productName.Should().Be(text); //Fluent assertion

            Assert.That(productName, Is.EqualTo(text)); //Nunit assertion
        }

        [Then("the total product count {string}")]
        public void ThenTheTotalProductCount(string expectedProductCount)
        {
            Assert.That(productPage.GetProductCount().ToString(), Is.EqualTo(expectedProductCount));  
        }

        [When("user add product {string} to basket")]
        public void WhenUserAddProductToBasket(string productName)
        {
            productPage.AddProductToCart(productName);
        }

        [Then("product count is {int}")]
        public void ThenProductCountIs(int expectedCount)
        {
            Assert.That(int.Parse(productPage.GetProductCountInCart()), 
                Is.EqualTo(expectedCount));
        }

        [When("user adds the following products")]
        public void WhenUserAddsTheFollowingProducts(DataTable dataTable)
        {
            var tableData = dataTable.CreateSet<products>();
            foreach (var prod in tableData)
            {
                productPage.AddProductsToCartByLoop(prod.productName).Click();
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