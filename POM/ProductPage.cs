namespace ReqnrolProjectSeptemberBatch2025.POM
{
    public class ProductPage
    {
        IWebDriver driver;
        public ProductPage(IWebDriver dri)
        {
            driver = dri;
        }

        //Locator
        IWebElement productName => 
            driver.CaptureElementByXpath("//span[@data-test='title']");

        ReadOnlyCollection<IWebElement> productCount => driver.CaptureElementsByXpath(
               "//div[@data-test='inventory-list']/div");

        IWebElement productToAdd(string productName) => 
            driver.CaptureElementByXpath(
                $"(//div[@data-test='inventory-item-name'][.='{productName}']//following::div//following::div/button)[1]");

        IWebElement getProductCountInCart =>
            driver.CaptureElementByXpath("//a[@data-test='shopping-cart-link']/span");

        IWebElement addProductToCart(string productName) =>
            driver.CaptureElementByXpath(
                    $"(//div[@data-test='inventory-item-name'][.='{productName}']//following::div//following::div/button)[1]");

        //Methods
        public string GetProductNameText(WebDriverWait wait)
        {
            wait.Until(ExpectedConditions.TextToBePresentInElement(productName, productName.Text));
            return productName.Text;
        }

        public int GetProductCount() => productCount.Count();

        public void AddProductToCart(string productName) => productToAdd(productName).Click();

        public string GetProductCountInCart() => getProductCountInCart.Text;

        public IWebElement AddProductsToCartByLoop(string productName) => addProductToCart(productName);
    }
}
