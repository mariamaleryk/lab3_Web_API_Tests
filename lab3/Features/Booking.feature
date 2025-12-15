Feature: Booking API CRUD

Scenario: 1 Create a new booking
    Given I have booking data
    When I send a POST request to create a booking
    Then the booking response status code should be 200
    And the response should contain a valid booking ID

Scenario: 2 Get booking details
    Given I have a valid booking ID
    When I send a GET request to fetch the booking
    Then the booking response status code should be 200
    And the received booking data should match the requested ID

Scenario: 3 Update booking details
    Given I have a valid booking ID
    And I am authorized as an admin
    When I update the booking total price to 999
    Then the booking response status code should be 200

Scenario: 4 Delete booking
    Given I have a valid booking ID
    And I am authorized as an admin
    When I send a DELETE request
    Then the booking response status code should be 201
