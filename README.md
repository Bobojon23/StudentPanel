Student Panel - Blazor

How to run

First start the API project:

dotnet restore
dotnet run

After that start the Blazor project:

dotnet restore
dotnet run

The API uses in-memory data, so no database setup is needed.

I used Blazor WebAssembly because it clearly shows communication with API through HttpClient and runs the UI in the browser.

API communication is handled through HttpClient inside the StudentsApiClient service instead of creating HttpClient directly in components.

OnInitializedAsync is used for loading data that is needed only once, for example courses.

OnParametersSetAsync is used in the student details page because the page depends on the id from the URL.

OnAfterRenderAsync is used for JS Interop after rendering.

Student creation form uses EditForm with validation attributes.

Observed students are stored in a shared state service registered in DI.

JS Interop is used for browser-related functionality like copying email.

RenderFragment<T> is used in the reusable table component.

ErrorBoundary is used around components that load API data.

Answers:

OnInitializedAsync runs once when the component starts.
OnParametersSetAsync runs when parameters change.

DOM-related code is usually placed in OnAfterRenderAsync because the page must be rendered first.

Singleton state in Blazor Server can be shared between users, so it should be used carefully.

Typed HttpClient keeps API communication cleaner and easier to manage.

NavLink automatically handles active routes unlike a normal anchor tag.

RenderFragment<T> allows reusable UI templates.

JS Interop is useful for browser-specific features that Blazor does not provide directly.

ErrorBoundary prevents UI crashes but should not replace normal validation and business logic handling.
