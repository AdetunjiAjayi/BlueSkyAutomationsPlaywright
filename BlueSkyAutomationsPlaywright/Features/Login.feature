Feature: Login to BlueSkyCitadel Demo

  Scenario: Valid user logs in successfully
    Given I navigate to the login page
    When I enter a valid username and password
    And I click the login button
    Then I should see the dashboard
    And the name of the User is displayed on the dashboard

    Scenario: Invalid user logs in unsuccessfully 
    Given I navigate to the login page
    When I enter a valid "Ruby" and "Rome"
    And I click the login button
    Then I should see the dashboard
    And the name of the User is displayed on the dashboard

    Scenario Outline: Invalid user logs in unsuccessfully using scenario outline
    Given I navigate to the login page
    When I enter a valid "<Username>" and "<Password>"
    And I click the login button
    Then I should see the dashboard
    And the name of the User is displayed on the dashboard

    Examples: 
    | Usename | Password |
    | Ruby    | Rome     |
    | Rubby   | Roman    |
    | Rubba   | Romen    |

