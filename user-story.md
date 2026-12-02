As a business owner, I want a web app where my staff can manage the products we sell at our local hardware store, so that we can replace our manual spreadsheet with one accurate, up-to-date catalog that only authorized staff can change.

Acceptance criteria:

The system should meet the following criteria

Products:

- Users can view the product list and search products by name.
- Only logged-in users can add, edit and delete products.
- Every product has a name, a code, a description and a price higher than zero.
- Invalid or empty data submission is rejected with a clear message for each field. 
- Deleting a product asks for user confirmation.

Users:

- A new user can create an account with an email and password.
- A registered user can log in and log out.
- Invalid login shows a generic error message.

Usabiity:

- The app works in modern browsers on mobile and desktop devices.
- Every action shows a success or error message depending on the result of operations.

Definition of done:

- All acceptance criteria are met end to end.
- Validation is enforced in the business layer and in the frontend.
- Unit tests cover the data access, business logic and API layers, using TDD.
- Seeded products and user accounts are created for demostration purpose.
- Document the project setup, how to run it, how to run the tests and demo credentials in the README file.