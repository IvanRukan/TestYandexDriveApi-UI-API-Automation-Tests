# TestYandexDriveApi UI/API Automation Tests

TestYandexDriveApi is a .NET UI and API test automation project for Yandex Disk. It combines browser-based checks with calls to the Yandex Disk REST API to verify that operations performed through the API are reflected in the web interface.

## What the test covers

The end-to-end scenario:

- signs in to Yandex Disk through the browser using locally configured account credentials;
- uses an OAuth token to call the Disk API;
- creates a generated text file through the API and verifies it in the UI;
- renames the file, uploads image content to its path, and checks the downloaded image against the uploaded bytes;
- moves the generated file to the trash, restores it, and permanently deletes it.

The test writes generated content to the configured Yandex Disk account. It is intended for a dedicated test account; it permanently deletes the file created by the scenario.

## Structure and approach

- **Page Object** classes represent Yandex Disk pages and browser interactions.
- **Steps** encapsulate UI workflows such as signing in.
- **API services** wrap Yandex Disk REST API operations.
- **Models and utilities** provide test data, configuration, and content verification.
- **NUnit** supplies the test framework and assertions.

## Configuration

- `Resources/settings.json` contains browser and Selenium settings.
- `Resources/projectConfig.json` contains the web/API base URLs and generated-file settings.
- `Resources/testData.json` contains scenario-specific file extensions and image path.
- `.env` supplies the Yandex account username, password, and OAuth token.

## Technology

- .NET 10
- NUnit
- Aquality.Selenium
- RestSharp
- DotNetEnv
