#!/usr/bin/env bash
# End-to-end demo: rename a customer and watch the order update via RabbitMQ.
# Start the system first:  docker compose up --build -d     (requires curl + jq)
set -euo pipefail
CUSTOMER_API=${CUSTOMER_API:-http://localhost:5001}
ORDER_API=${ORDER_API:-http://localhost:5002}
JSON="Content-Type: application/json"

echo "1. Create customer 'Ada Lovelace' (Customer API)"
customer=$(curl -s -X POST "$CUSTOMER_API/v1/Customer" -H "$JSON" \
  -d '{"firstName":"Ada","lastName":"Lovelace","birthday":"1990-12-10","age":36}')
id=$(jq -r .id <<< "$customer")
jq -c '{id, firstName, lastName}' <<< "$customer"

echo; echo "2. Create and pay an order for her (Order API)"
order=$(curl -s -X POST "$ORDER_API/v1/Order" -H "$JSON" \
  -d "{\"customerGuid\":\"$id\",\"customerFullName\":\"Ada Lovelace\"}")
curl -s -X PUT "$ORDER_API/v1/Order/Pay/$(jq -r .id <<< "$order")" | jq -c '{id, customerFullName}'

echo; echo "3. Rename customer to 'Ada King' -> event published to RabbitMQ"
curl -s -X PUT "$CUSTOMER_API/v1/Customer" -H "$JSON" \
  -d "{\"id\":\"$id\",\"firstName\":\"Ada\",\"lastName\":\"King\",\"birthday\":\"1990-12-10\",\"age\":36}" \
  | jq -c '{id, firstName, lastName}'
sleep 2

echo; echo "4. Order API consumed the event - the order now shows the new name"
curl -s "$ORDER_API/v1/Order" | jq -c --arg id "$id" '.[] | select(.customerGuid == $id) | {id, customerFullName}'
