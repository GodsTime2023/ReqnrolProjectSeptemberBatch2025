Feature: Products

As a user i want to be able to add product to basket.

Given: Initialization step
When: Action step
Then: Confirmation step
And: Continuation step - After every Given or When or Then
But: Negative step

Rule: Discription (Condition) - Country Uk or Us


@Smoke
Scenario: Add product to basket
	Given user is on login page
	When enters username and password
	Then user should be logged in
	And the total product count 6
	#When user add product 'Sauce Labs Bike Light' to basket
	#And user add product 'Sauce Labs Onesie' to basket
	#And user add product 'Test.allTheThings() T-Shirt (Red)' to basket
	#When user adds the following products
	#| productName                       |
	#| Sauce Labs Bike Light             |
	#| Sauce Labs Onesie                 |
	#| Test.allTheThings() T-Shirt (Red) |
	And user add the following amount of products
	| product1              | product2          |
	| Sauce Labs Bike Light | Sauce Labs Onesie |
	Then product count is 2