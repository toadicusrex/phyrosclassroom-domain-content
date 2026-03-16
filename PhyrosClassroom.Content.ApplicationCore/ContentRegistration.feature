Feature: Content registration

Scenario: Registering a content makes the read model available
	Given the Content application composition is configured
	When I register a content named "Alice" "Bennett"
	Then the registered content can be retrieved from the query side
