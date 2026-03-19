# Phyros Configuration API

The Phyros Configuration API is used by most/all Phyros applications to fetch their configuration settings, rather than using other systems like local appsettings values or database tables. It's also used for Feature Toggles.

## Build and Test

- Pull down the code
- Navigate to `/src` and run `dotnet test` or open the solution file in your IDE of choice and build/test from there.

## How to Update Configuration Settings

Currently this is done via Swagger.

## How to Update Feature Toggles

The root of the application contains a Blazor application. Navigate to the Feature Toggles section and you will see all of the toggles for the current Organizational Unit (OU). By default the root (empty) OU, also called "Phyros", is used. You can create a new OU under the root.

When configuring different levels of OUs, use a `.` to separate them.

Examples:

- '' (empty) OU: `Phyros`
- 'development' OU: `development`
- 'todd.shed' OU: `todd.shed`

Avoid using other separators like "/" or "-".

