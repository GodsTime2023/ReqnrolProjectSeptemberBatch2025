Feature: Products

As a user i want to be able to add product to basket.

Given: Initialization step
When: Action step
Then: Confirmation step
And: Continuation step - After every Given or When or Then
But: Negative step

Rule: Discription (Condition) - Country Uk or Us

	    //TODO: Read url from json - (Done)
        //Run test via terminal - (Done)
        //POM - (Done)
        //Extension methods - (Done)
        //DataTransformation - (Pending)
        //GIT - (Pending)
        //CI/CD - (Pending)

@Smoke @Regression
Scenario: Add product to cart
	Given user is on login page
	When enters username "standard_user" and password "secret_sauce"
	Then user should be logged in and text 'Products' is displayed
	And the total product count '6'
	And user add the following amount of products
	| product1              | product2          |
	| Sauce Labs Bike Light | Sauce Labs Onesie |
	Then product count is 3

@Regression
Scenario: Add product to cart 2
	Given user is on login page
	When enters username "standard_user" and password "secret_sauce"
	Then user should be logged in and text 'Products' is displayed
	And the total product count '6'
	When user add product 'Sauce Labs Bike Light' to basket
	And user add product 'Sauce Labs Onesie' to basket
	And user add product 'Test.allTheThings() T-Shirt (Red)' to basket
	Then product count is 3

@Regression
Scenario: Add product to cart 3
	Given user is on login page
	When enters username "standard_user" and password "secret_sauce"
	Then user should be logged in and text 'Products' is displayed
	And the total product count '6'
	When user add product 'Sauce Labs Bike Light' to basket
	And user add product 'Sauce Labs Onesie' to basket
	And user add product 'Test.allTheThings() T-Shirt (Red)' to basket
	Then product count is 3