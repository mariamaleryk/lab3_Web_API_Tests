Feature: Echoes API Tests

Scenario: Get all quotes with pagination
    Given I am ready to use Echoes API
    When I request all quotes with page 1 and perPage 5
    Then the Echoes response status code should be 200
    And I should receive exactly 5 quotes in the list
    And the current page should be 1

Scenario: Get specific quote by ID
    Given I am ready to use Echoes API
    When I request the Echoes quote with ID 1
    Then the Echoes response status code should be 200
    And the Echoes quote author should be "Albert Einstein"

Scenario: Get random quote
    Given I am ready to use Echoes API
    When I request a random Echoes quote
    Then the Echoes response status code should be 200
    And the Echoes quote should have an ID

Scenario: Get random quote filtered by Author
    Given I am ready to use Echoes API
    When I request a random quote by author "Gandhi"
    Then the Echoes response status code should be 200
    And the Echoes quote author should contain "Gandhi"