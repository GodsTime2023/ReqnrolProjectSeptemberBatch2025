Feature: Login

As a user i want to be able to login to the 
platform with valid creds

Locators - Id, Name, LinkText, PartialLinkText, Tagname, 
xpath, CssSelector,Classname

Rule: Specificing conditions (Must be a valid cred)


@Login
Scenario: Valid login test 1
	Given user is on login page
	When enters username and password
	Then user should be logged in
	And the total product count 6