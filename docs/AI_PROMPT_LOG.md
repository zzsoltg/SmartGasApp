
# AI Prompt Log

---

## Repository: `projektmunka-zzsoltg`
**Purpose:** Dokumentálja az AI-asszisztált fejlesztés során használt promptokat, modelleket, eredményeket és problémákat.

---

## Branch: `docs/specification`
### Main goal: Complete the first issue of the project and have a proper documentation.

#### Prompt No. 1
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Complete the full documentation as the Issue description requires it.
Before you start please note that the description is in Hungarian, and
also the .md files that you are about to modifiy has to be written in Hungarian.
```
</details>

**Results:**
- The documentation has been completed as per the issue description.
- The .md files have been written in Hungarian as required.
- All necessary sections and details have been included to ensure comprehensive coverage of the topic.

**Problems:**
- The engine completed the task without any major issues.

---

## Branch: `feature/main-layout`
### Main goal: Complete the second issue of the project and create the UI of the app.

#### Prompt No. 2
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Hey create the first homepage for my application according to the details, we've fixed in the documentation.
If you need any access to data models or any backend services that are currently non-exsitant, please mock it.
Also, please make sure to handle the error 404 when the user tries to access a page, that has not yet been created.
Please use a unified and modern design. Please consider the following requirements also:

[.md of the 2nd issue pasted]
```
</details>

**Results:**
- The homepage for the application has been created according to the specified details in the documentation.

**Problems:**
- The error 404 wasn't handled properly, and the user experience was affected when trying to access non-existent pages. Exception was thrown instead of showing a user-friendly error message, which could lead to confusion for users and cause damage in the data, the user wants to save. The problem got handled manually.

---

#### Prompt No. 3
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Okay. Your next task is to create the full structure of the sitemap.
You only have to care about the frontend, mock all of the data. Please keep the unified design pattern.
```
</details>

**Results:**
- Other components of the sitemap have been created, following the unified design pattern.
- All necessary pages and sections have been included to ensure a comprehensive structure for the application.
- The data has been mocked as required to facilitate the development process.

**Problems:**
- The design is poor and have some visual bugs, especially on mobile view and on hovers. It has to be improved later.

---

#### Prompt No. 4
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Implement a hamburger menu for the navbar. Use the simpliest method,
and don't modify anything else only the navbar.
```
</details>

**Results:**
- Nav Bar collapses into a hamburger menu on smaller screens, improving the user experience on mobile devices.

**Problems:**
- Minor design modification is required

---

#### Prompt No. 5
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Implement a modal dialog at the MetersPage.razor that appears when the user wants to add a new gas meter to their account.
Use the RadzenDialogService, and make the dialog return the MeterViewModel can be saved in later phase of the project.
At this point of the development we don't need to store any of the data, just add the returned MeterViewModel to the Meters list.
Please design a custom css for the modal dialog that fits the design of the website.
```
</details>

**Results:**
- A modal window appears when the user clicks on the "Add New Gas Meter" button on the MetersPage.razor.

**Problems:**
- The modell acomplished the task without any malfunctions.

---

## Branch: `feature/reading`
### Main goal: Complete the complete CRUD, entities, have proper database connection

Due to I had to work in an environment, where I couldn't access any AI engines, I had to complete the development on my own.
At this pahse of the project I didn't use any AI modells, and completed the implementation by myself.

---

## Branch: `test/unit-test`
### Main goal: Have 10 Unit test and E2E test, that are running after ``` dotnet run ``` command

#### Prompt No. 6
**Used model:** Gemini Pro 3.1

<details>
<summary>Prompt Text</summary>

```
Implement a fully working Test.csproj for the current Blazor project. The project has to contain 10 unit test and a happy path
E2E test. They should build and run and succeed after typing dotnet run in the console.
My requirements:
- Test the repository logic with xUnit tests
- Test user login procedure with E2E, while the application runs locally
```
</details>

**Results:**
- Tests are created, running, and succeeding.

**Problems:**
- The modell acomplished the task without any malfunctions.