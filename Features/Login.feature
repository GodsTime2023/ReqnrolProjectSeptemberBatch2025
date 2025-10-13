Feature: Login

As a user i want to be able to login to the 
platform with valid creds

Locators - Id, Name, LinkText, PartialLinkText, Tagname, 
xpath, CssSelector,Classname

Rule: Specificing conditions (Must be a valid cred)


@Login
Scenario: Valid login test 1
	Given user is on login page
	When enters username "standard_user" and password "secret_sauce"
	Then user should be logged in and text 'Products' is displayed
	And the total product count '6'