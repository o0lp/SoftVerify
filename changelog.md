[[_TOC_]]
# 1.4.5

### Updates
- **Addressed 'nullable reference types should only be used in code within a '#nullable' annotations context' warning**
- **`Directory.Packages.props`: Added additional entries that evaluate version based on target framework**
- **`FeatureFlagExtensions.cs`: Refactored GetFeatureFlagByFlagKey to return a FeatureFlagResponse object instead of null when the environment is invalid**
- **`FluentWaitExtensions`: Refactored FluentWait class to allow the addition of IgnoredExceptionTypes**
- **`FluentWaitExtensionsTests`: Added unit tests for the new ignoredExceptionTypes parameter in FluentWaitBuilder**
- **`FluentWaitBuilder.cs`: Added List<Type> ignoredExceptionTypes = null parameter to extension method**
- **`FluentWaitTests`: Created test class and added unit tests for `FluentWait.cs`**
- **`FrameworkTestingSettings`: Simplified workflow in constructor**
- **`JsonServiceClientExtensions.cs`: Refactored test to as async**
- **NuGet package references updated**
  | Package | Old | New | TargetFramework |
  |---|---|---|
  | `Appium.WebDriver` | 9.0.0 | 9.1.0 | net10.0 |
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.15 | 11.0.1 | net10.0 or net11.0 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.15 | 10.0.16 | net10.0 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.15 | 11.0.1 | net11.0 |
  | `Microsoft.Bcl.Cryptography` | 10.0.15 | 11.0.1 | net10.0 or net11.0 |
  | `Microsoft.CodeCoverage` | 18.12.0 | 18.13.0 | net10.0 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.15 | 11.0.1 | net10.0 or net11.0 |
  | `Microsoft.Graph` | 6.10.0 | 6.12.0 | net10.0 |
  | `Microsoft.Identity.Web` | 4.18.0 | 4.19.0 | net10.0 |
  | `Microsoft.NET.Test.Sdk` | 18.12.0 | 18.13.0 | net10.0 |
  | `Microsoft.Playwright` | 1.64.1 | 1.65.2 | net10.0 |
  | `Microsoft.Playwright.MSTest.v4` | 1.64.1 | 1.65.2 | net10.0 |
  | `Microsoft.TestPlatform.ObjectModel` | 18.12.0 | 18.13.0 | net10.0 |
  | `Microsoft.TestPlatform.TestHost` | 18.12.0 | 18.13.0 | net10.0 |
  | `MimeKit` | 4.18.2 | 5.1.0 | net10.0 |
  | `Selenium.Support` | 4.52.0 | 4.55.0 | net10.0 |
  | `Selenium.WebDriver` | 4.52.0 | 4.55.0 | net10.0 |
  | `ServiceStack` | 10.5.0  | 10.6.0 | net10.0 |
  | `ServiceStack.Text` | 10.5.0 | 10.6.0 | net10.0 |
  | `System.Management` | 10.0.15 | 11.0.1 | net10.0 or net11.0 |
  | `System.Security.Cryptography.Xml` | 10.0.15 | 10.0.16 | net10.0 or net11.0|

- **Marked failing Playwright/SalesForce tests ignored**
- **Revised versions in .csproj files for NuGet packages**
- **Removed transitive NuGet package references from .csproj files**
- **Ran dotnet format to address whitespace issues**

# 1.4.4

### Updates
- Added SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP to make global EdgeDriver process cleanup configurable and prevent potential interference between concurrent automation jobs on shared agent machines.

- Preserved existing cleanup behavior by default to maintain backward compatibility.

## 1.4.3

### Updates
- **OAuth request logging controls propagated:** Added `suppressLogging`, `allowNullData`, and `displayUrls` support throughout B2C, client-credentials, multi-step authentication, and legacy ROPC flows.

- **Sensitive URL values redacted:** Password, client secret, and `pw` query parameter values are now masked when request URLs are written to test logs.

- **NuGet packages updated** —
  | Package | Version |
  |---|---|
  | `Microsoft.Data.SqlClient.Extensions.Azure` | 7.1.2 |
  | `Microsoft.Data.SqlClient` | 7.1.2 |
  | `Microsoft.NET.Test.Sdk` | 18.12.0 |
  | `MSTest.TestAdapter` | 4.5.3 |
  | `MSTest.TestFramework` | 4.5.3 |
  | `ServiceStack` | 10.5.0 |

## 1.4.2

### Updates
- **NuGet packages updated** —
  | Package | Version |
  |---|---|
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.15 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.15 |
  | `Microsoft.Graph` | 6.10.0 |
  | `Microsoft.Identity.Web` | 4.18.0 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.15 |
  | `Microsoft.Playwright` | 1.64.1 |
  | `Microsoft.Playwright.MSTest.v4` | 1.64.1 |
  | `MSTest.TestAdapter` | 4.5.2 |
  | `MSTest.TestFramework` | 4.5.2 |
  | `Polly` | 8.9.1 |
  | `Selenium.Support` | 4.52.0 |
  | `Selenium.WebDriver` | 4.52.0 |
  | `System.Management` | 10.0.15 |
  | `System.Security.Cryptography.Xml` | 10.0.15 |

## 1.4.1

### Updates

- **Delegated member ID suffix handling improved:** `GetDelegatedAccessToken` now appends the medical TPA suffix only when the supplied medical member ID does not already include it. Dental/Vision member IDs are handled the same way with the Dental/Vision suffix, preventing duplicate suffixes in delegated-access requests.

- **Medical delegated-access wrapper updated:** `GetMedicalMemberDelegatedAccessToken` now resolves a medical member ID through Test User Finder when one is not supplied, applies the configured default when no member is found, and routes the resulting ID through the shared delegated-access method.

- **Dental/Vision delegated-access wrapper updated:** `GetDentalVisionMemberDelegatedAccessToken` now resolves medical and Dental/Vision member IDs independently when they are not supplied, supports separate TPA divisions, applies configured fallback member IDs, and sends both identifiers to the Authorization service.

- **Delegated-access parameters expanded:** Added configurable member ID defaults, medical and Dental/Vision suffixes, TPA IDs, TPA divisions, line-of-business filtering, and member-list indexes for the medical and Dental/Vision delegated-access methods.

## 1.4.0

### Updates

- **OAuth B2C authentication support added:** Added the `OAuthB2C` implementation and updated token flows for authorization, self-asserted sign-in, SAML assertion consumption, and delegated access tokens. Existing ROPC APIs remain available as obsolete compatibility wrappers.

- **OAuthToken convenience wrappers added:** Added application-specific B2C wrapper methods and documented their related `settings.runsettings` parameters:
  | Method | Related runsettings parameters |
  |---|---|
  | `GetAdminPortalOAuthToken` | `ADMIN_PORTAL_OAUTH_B2C_BASE_URL`, `ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID`, `ADMIN_PORTAL_OAUTH_B2C_PASSWORD`, `ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME`, `ADMIN_PORTAL_OAUTH_B2C_PROMPT`, `ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL`, `ADMIN_PORTAL_OAUTH_B2C_SCOPE`, `ADMIN_PORTAL_OAUTH_B2C_TENANT_ID`, `ADMIN_PORTAL_OAUTH_B2C_USERNAME` |
  | `GetAdminPortalIdToken` | `ADMIN_PORTAL_OAUTH_B2C_BASE_URL`, `ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID`, `ADMIN_PORTAL_OAUTH_B2C_PASSWORD`, `ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME`, `ADMIN_PORTAL_OAUTH_B2C_PROMPT`, `ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL`, `ADMIN_PORTAL_OAUTH_B2C_SCOPE`, `ADMIN_PORTAL_OAUTH_B2C_TENANT_ID`, `ADMIN_PORTAL_OAUTH_B2C_USERNAME` |
  | `GetWorkPartnersAbsenceMonitorIdToken` | `WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL`, `WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID`, `WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD`, `WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME`, `WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT`, `WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL`, `WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE`, `WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID`, `WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME` |
  | `GetWorkPartnersConsumerPortalIdToken` | `WP_CONSUMERPORTAL_OAUTH_B2C_BASE_URL`, `WP_CONSUMERPORTAL_OAUTH_B2C_CLIENT_ID`, `WP_CONSUMERPORTAL_OAUTH_B2C_PASSWORD`, `WP_CONSUMERPORTAL_OAUTH_B2C_POLICY_NAME`, `WP_CONSUMERPORTAL_OAUTH_B2C_PROMPT`, `WP_CONSUMERPORTAL_OAUTH_B2C_REDIRECT_URL`, `WP_CONSUMERPORTAL_OAUTH_B2C_SCOPE`, `WP_CONSUMERPORTAL_OAUTH_B2C_TENANT_ID`, `WP_CONSUMERPORTAL_OAUTH_B2C_USERNAME` |
  | `GetMemberSiteIdToken` | `UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL`, `UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID`, `UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD`, `UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME`, `UPMC_MEMBERSITE_OAUTH_B2C_PROMPT`, `UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL`, `UPMC_MEMBERSITE_OAUTH_B2C_SCOPE`, `UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID`, `UPMC_MEMBERSITE_OAUTH_B2C_USERNAME` |
  | `GetMedicalMemberDelegatedAccessToken` | Uses `GetAdminPortalIdToken` and therefore the `ADMIN_PORTAL_OAUTH_B2C_*` parameters. When the member ID is not supplied, it also uses `TUF_SEARCH_API_URL`, `TUF_OCP_APIM_SUBSCRIPTION_KEY`, `TUF_USERNAME`, `TUF_PASSWORD`, `TUF_OAUTH_POLICY_NAME`, `TUF_OAUTH_PROMPT`, `TUF_OAUTH_TENANT_ID`, `TUF_OAUTH_SCOPE`, `TUF_OAUTH_CLIENT_ID`, `TUF_OAUTH_REDIRECT_URL`, and `TUF_OAUTH_BASE_URL`. |
  | `GetEmployerPlaceAcaIdToken` | `EMPLOYER_PLACE_OAUTH_B2C_BASE_URL`, `EMPLOYER_PLACE_OAUTH_B2C_CLIENT_ID`, `EMPLOYER_PLACE_OAUTH_B2C_PASSWORD`, `EMPLOYER_PLACE_OAUTH_B2C_POLICY_NAME`, `EMPLOYER_PLACE_OAUTH_B2C_PROMPT`, `EMPLOYER_PLACE_OAUTH_B2C_REDIRECT_URL`, `EMPLOYER_PLACE_OAUTH_B2C_SCOPE`, `EMPLOYER_PLACE_OAUTH_B2C_TENANT_ID`, `EMPLOYER_PLACE_OAUTH_B2C_USERNAME` |
  | `GetEmployerPlaceMuwIdToken` | `EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID`, `EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME` |

- **OAuth settings migrated to B2C naming:** Added B2C settings support and compatibility aliases for existing ROPC configuration values. B2C query parameter types are now available alongside the existing ROPC values.

- **Salesforce authentication updated:** Salesforce authentication now uses B2C flows internally, including ID token acquisition and Salesforce session-cookie authentication. Employer Place and Employer Place MUW defaults are supported through `EmployerPlaceType`, which defaults to ACA.

- **Employer Place settings added:** Added configurable OAuth B2C settings for Employer Place and Employer Place MUW, along with independent `ApiSettingsToApply` flags for loading each configuration.

- **Additional application settings added:** Added OAuth B2C settings models for MemberSite, Consumer Portal, Admin Portal, and Absence Monitor.

- **Test User Finder expanded:** Added test-user lookup methods for TPA ID, TPA client, and TPA division, including medical-member convenience methods.

- **OAuth and authentication tests updated:** Renamed the OAuth ROPC test suite to OAuth B2C, added B2C flow coverage, and expanded delegated-token validation to verify the expected medical member claim.

- **B2C test trait added:** Added the `B2C` test trait for categorizing B2C authentication tests.

## 1.3.13

### Updates
- **NuGet packages updated** — 
  | Package | Version |
  |---|---|
  | `AndroidSdk` | 0.36.0 |
  | `Appium.WebDriver` | 9.0.0 |
  | `MimeKit` | 4.18.2 |
  | `ServiceStack` | 10.4.2|
  | `Microsoft.Playwright` | 1.64.0 |
  | `Playwright.MSTest.v4` | 1.64.0 |

## 1.3.12

### Updates

- **Microsoft sign-in completion fixed (Playwright):** `LoginMicrosoftAndNavigate` awaits the Sign in click through the logged `RunAndWait` helper. The async overload now supports omitted options without selecting an async-void `Action`. By default, the login helper waits only to leave the Microsoft login endpoint, retaining verification-prompt, closed-page and timeout failures. Consumers own application readiness; leaving Microsoft or reaching a callback does not prove application authentication. Set the new optional `waitForApplicationUrl: true` to additionally require the `appUrl` origin and normalized path, plus query/fragment when supplied, and DOM content loaded. Waits are bounded and do not use network idle.

- **Shared navigation waits (Playwright):** Predicate URL waits now use the existing action/wait extensions with millisecond timeouts and tracing groups. Microsoft departure observes navigation commit without destination DOM validation; the click and wait slices share one deadline. Existing URL/load-state wrappers propagate non-timeout errors when `failOnTimeout` is true, retaining their default soft behavior.

- **Public IP lookup timeout unit fixed (Domain):** `NetworkMachineInfo.GetPublicIpAddressAsync` now treats its timeout as milliseconds (default 7.5 seconds instead of 7500 seconds).

- **POL Admin login integration test added:** `POL_Admin_Login_Should_Succeed` (`TestCategory=POLAdmin`) signs in to Admin Portal, verifies the Provider OnLine dashboard, opens Administration, and checks the `/provider-online-admin` route and `OAA Application Requests` readiness.

## 1.3.11

### Updates

- **Keyboard tab-order accessibility testing added:** Added purpose-built, application-defined keyboard focus-order verification for both Selenium and Playwright. Tests declare the expected focus sequence and the framework verifies that the browser's actual `Tab` / `Shift+Tab` traversal matches it. The library deliberately does not infer correctness from DOM order, screen position, or `tabindex`, because WCAG 2.4.3 Focus Order requires sequential navigation to preserve meaning and operability, which cannot be determined without application context.

- **Shared driver-independent result types added** under `Upmc.Automation.Domain.Axe`, so assertions are identical regardless of the automation framework:
  | Type | Purpose |
  |---|---|
  | `FocusNavigationDirection` | Forward (`Tab`) or Reverse (`Shift+Tab`) traversal |
  | `FocusTransition` | One observed focus move, including expected/previous/actual element, pass state, and failure reason |
  | `TabOrderResult` | Ordered transitions, overall pass state, first failure message, and visited elements |

- **Selenium usage** via `TabOrderTester`:
```csharp
var result = new TabOrderTester(WebDriver).Test(
[
    new FocusTarget { Name = "First Name", Locator = By.Id("fname") },
    new FocusTarget { Name = "Last Name", Locator = By.Id("lname") },
    new FocusTarget { Name = "Email", Locator = By.Id("email") }
]);

result.Passed.Should().BeTrue(result.FailureMessage);
```
  `TabOrderTester` takes the `EventFiringWebDriver` exposed by `SeleniumBase.WebDriver`, matching the driver type used elsewhere in the Selenium project.

- **Playwright usage** via the `IPage.TestTabOrder` extension:
```csharp
var result = await page.TestTabOrder(
[
    new FocusTarget { Name = "First Name", Locator = p => p.GetByLabel("First Name") },
    new FocusTarget { Name = "Last Name", Locator = p => p.GetByLabel("Last Name") },
    new FocusTarget { Name = "Save", Locator = p => p.GetByRole(AriaRole.Button, new() { Name = "Save" }) }
]);
```

- **Focus-cycle boundary verification added:** `TestFocusWrap(fromTarget, expectedTarget)` verifies a single boundary transition, such as wrapping from the last control in a modal dialog back to its first control, in both Selenium and Playwright.

- **`FocusTarget` supports conditional and application-specific behavior:** `IncludeWhen` allows a target to opt out of the current run for responsive layouts, feature flags, or application state, and `Validate` with `ValidationFailureMessage` allows application-specific verification after focus reaches the target.

- **`TabOrderOptions` controls traversal behavior** in both frameworks:
  | Option | Default | Purpose |
  |---|---|---|
  | `ElementTimeout` | 5 seconds | Wait for a target to become visible and enabled |
  | `FocusTimeout` | 2 seconds | Wait for focus to move after one keyboard action |
  | `PollingInterval` | 100 ms | Polling interval while waiting for focus to move |
  | `Direction` | `Forward` | Traversal direction |
  | `InitializeFocus` | `true` | Establish focus on the first target before traversal; set to `false` when the application or fixture establishes focus itself |
  | `MaximumUnexpectedElements` | `0` | Number of undeclared focus targets tolerated between two expected targets |
  | `AfterNavigation` | `null` | Hook invoked after each keyboard action, for animation or rendering waits |
  | `FocusInitializer` | `null` | Replace default focus behavior for iframes, shadow DOM, or custom widgets |
  | `Navigate` | `null` | Replace the default `Tab` / `Shift+Tab` keyboard implementation |

- **Strict-by-default unexpected element handling:** `MaximumUnexpectedElements` defaults to `0`, so traversal fails on the first undeclared focusable element rather than silently skipping it, because a newly introduced control can otherwise hide a regression. Set a positive value to tolerate that many undeclared targets.

- **Playwright navigation resilience:** Execution-context loss during traversal or wrap testing is now reported as a failed `FocusTransition` with diagnostics rather than surfacing a raw `PlaywrightException`, and JavaScript handles are disposed quietly so handle-invalidation does not mask the original failure.

- **Test coverage added** for the new behavior in both frameworks:
  | Project | Test class | Coverage |
  |---|---|---|
  | `Playwright.Tests` | `PlaywrightTests` | Declared sequence match, reverse direction, incorrect declared sequence failure, and focus wrap |
  | `Selenium.Tests` | `TabOrderTests` | Declared sequence match, reverse direction, incorrect declared sequence failure, `MaximumUnexpectedElements` tolerance, and focus wrap |

> **Note:** A passing result means the observed traversal matched the application's declared expectation. It does not independently prove the declared expectation satisfies WCAG 2.4.3. Continue to use axe-core via `RunAxe` / `RunAxeCheck` for programmatically detectable rules, and manual review where human judgment is required.

## 1.3.10

### Updates

- **Test User Finder support added:** Added TUF API request, response, and test-user models with reusable helpers for searching by member ID, IAM username, name, line of business, plan code, and combined criteria.

- **TUF search behavior:** searches use the Test User Finder free-text search payload across `firstName`, `lastName`, `memberId`, `planCode`, and `iam_username`.

- **TUF OAuth and APIM configuration added:** Added runsettings-backed TUF search URL, subscription key, username/password, and OAuth ROPC settings, including validation that logs a diagnostic and returns an empty response when the search URL is missing.

- **TUF request URL handling improved:** Added absolute URL support and slash-safe URL composition for API requests, preventing malformed endpoint URLs.

- **TUF response handling improved:** Successful JSON responses labeled as `text/plain` are now deserialized correctly, and unusable TUF responses are logged and converted to an empty response so unrelated tests can continue.

- To use the TUF search helpers, add the following to your `.runsettings` file:
```xml 
		<!--TEST USER FINDER-->
		<Parameter name="TUF_SEARCH_API_URL" value="%{TUF_SEARCH_API_URL}%" />
		<Parameter name="TUF_OCP_APIM_SUBSCRIPTION_KEY" value="%{TUF_OCP_APIM_SUBSCRIPTION_KEY}%" />
		<Parameter name="TUF_USERNAME" value="%{ADMIN_PORTAL_OAUTH_ROPC_USER_NAME}%" />
		<Parameter name="TUF_PASSWORD" value="%{ADMIN_PORTAL_OAUTH_ROPC_USER_PASSWORD}%" />
		<Parameter name="TUF_OAUTH_POLICY_NAME" value="%{ADMIN_PORTAL_OAUTH_ROPC_POLICY_NAME}%" />
		<Parameter name="TUF_OAUTH_PROMPT" value="%{ADMIN_PORTAL_OAUTH_ROPC_PROMPT}%" />
		<Parameter name="TUF_OAUTH_TENANT_ID" value="%{ADMIN_PORTAL_OAUTH_ROPC_TENANT_ID}%" />
		<Parameter name="TUF_OAUTH_APPLICATION_ID" value="%{ADMIN_PORTAL_OAUTH_ROPC_APPLICATION_ID}%" />
		<Parameter name="TUF_OAUTH_SCOPE" value="%{ADMIN_PORTAL_OAUTH_ROPC_SCOPE}%" />
		<Parameter name="TUF_OAUTH_CLIENT_ID" value="%{ADMIN_PORTAL_OAUTH_ROPC_CLIENT_ID}%" />
		<Parameter name="TUF_OAUTH_REDIRECT_URL" value="%{ADMIN_PORTAL_OAUTH_ROPC_REDIRECT_URL}%" />
		<Parameter name="TUF_OAUTH_BASE_URL" value="%{ADMIN_PORTAL_OAUTH_ROPC_BASE_URL}%" />
```

- **NuGet packages updated** — all non-major version bumps; no breaking changes for consumers:
  | Package | Version |
  |---|---|
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.13 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.13 |
  | `Microsoft.Data.SqlClient.Extensions.Azure` | 7.1.1 |
  | `Microsoft.Graph` | 6.8.0 |
  | `Microsoft.Identity.Web` | 4.16.1 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.13 |
  | `Microsoft.Data.SqlClient` | 7.1.1 |
  | `Microsoft.NET.Test.Sdk` | 18.11.0 |
  | `Microsoft.Playwright` | 1.63.0 |
  | `Microsoft.Playwright.MSTest.v4` | 1.63.0 |
  | `MimeKit` | 4.18.1 |
  | `Moq` | 4.21.0 |
  | `MSTest.TestAdapter` | 4.5.1 |
  | `MSTest.TestFramework` | 4.5.1 |
  | `Polly` | 8.8.0 |
  | `Selenium.Support` | 4.51.0 |
  | `Selenium.WebDriver` | 4.51.0 |
  | `ServiceStack` | 10.4.0 |
  | `System.Management` | 10.0.13 |
  | `System.Security.Cryptography.Xml` | 10.0.13 |

## 1.3.9

### Updates

- **SPA navigation waits anchored to preloader (Playwright):** `WaitForLoadState(...)` now accepts a `waitForNewPageLoad` flag that anchors the wait to an asynchronous SPA route change, preventing "ready"/"hidden" checks from passing instantly against the stale previous page.

- **`WaitForPreloaderCycle` added (Playwright):** New extension method that tolerantly waits for the framework-configured preloader to appear, then disappear, marking the real end of the load cycle. Appearance is best-effort so navigations that never show a preloader do not cause false timeouts.

- **Framework-owned preloader configuration:** Added `PRELOADER_SELECTOR` (default `div.loading-screen`) and `PRELOADER_APPEARANCE_TIMEOUT_SECONDS` (default `5`) to `PlaywrightSettings`, both overridable from test context properties (e.g. `.runsettings`), so page objects no longer hardcode the preloader selector.


## 1.3.8

### Updates

- **Playwright navigation flow refactored:** `PageBase.NavigateToPage(...)` now supports a consumer-facing options model (`NavigateToPageOptions`) with centralized action + wait orchestration, reducing overload brittleness and keeping route/wait behavior consistent.

- **URL wait behavior corrected for route transitions:** Navigation overloads now map URL predicates consistently so `WaitingOptions.WaitForUrl` scenarios (for example `/contact`) wait on the intended URL transition.

- **Microsoft login locator resilience improved:** Added additional fallback locators for `usernameField`, `nextButton`, `passwordField`, and `signInButton` to handle common Entra/Microsoft sign-in DOM variants.

- **Microsoft login preflight validation added:** `LoginMicrosoftAndNavigate(...)` now throws a detailed `TestException` when `throwErrorForNullUserDetails` is enabled and username/password are null, and performs URL sanity checks to re-navigate to `appUrl` when current page context is invalid.

- **Waiting test reliability improved:** Updated `RunAndWait_SyncShortcut_WaitForResponseStatus_ActionInvoked` to trigger a deterministic `fetch` call during the sync action so response-status waits do not time out on incidental network traffic.

- **NuGet packages updated** — all non-major version bumps; no breaking changes for consumers:
  | Package | Version |
  |---|---|
  | `Appium.WebDriver` | 8.4.0 |
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.12 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.12 |
  | `Microsoft.Data.SqlClient` | 7.0.3 |
  | `Microsoft.Data.SqlClient.Extensions.Azure` | 7.0.3 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.12 |
  | `Microsoft.Graph` | 6.6.0 |
  | `Microsoft.NET.Test.Sdk` | 18.10.0 |
  | `MSTest.TestAdapter` | 4.4.0 |
  | `MSTest.TestFramework` | 4.4.0 |
  | `Selenium.Support` | 4.49.0 |
  | `Selenium.WebDriver` | 4.49.0 |
  | `ServiceStack` | 10.2.0 |
  | `System.Management` | 10.0.12 |
  | `System.Security.Cryptography.Xml` | 10.0.12 |

## 1.3.7

### Updates

- **Axe result deserialization hardened:** Added support for nested `target` selector arrays in Axe JSON via `AxeTargetListJsonConverter`, preventing false failures when sites return mixed target shapes.

- **Axe suppression support added (Playwright + Selenium):** `RunAxeCheck(...)` now supports `ignoredRules` and `ignoredRuleTargets` so teams can suppress known violations while still failing on remaining findings.

- **Stale suppression enforcement:** `RunAxeCheck(...)` now fails when any configured ignored rule or ignored rule-target does not match current violations, forcing suppression lists to stay current.

- **Suppression processing centralized in Domain:** Added shared suppression models/processor (`AxeIgnoredRuleTarget`, `AxeSuppressionResult`, `AxeSuppressionProcessor`) and integrated suppression summary logging into Axe scan output.

## 1.3.6

### Updates

- **Shared axe-core foundation (Domain):** Moved shared accessibility components into Domain (`AxeScripts`, `AxeResults` models, `AxeHtmlReportWriter`, `AxeLogMessageBuilder`) so Playwright and Selenium use the same scan, logging, and report pipeline.

- **Selenium `RunAxeCheck` added (PageObjectsBase):** Added Selenium parity for the Playwright flow, including artifact naming from description/URL, HTML report generation, optional violation screenshot capture, structured axe logging, and `TestException` on violations.

- **Legacy Selenium element accessibility methods deprecated:** Marked `WebControlAccessibility` accessibility test methods as `[Obsolete]` with migration guidance to `RunAxeCheck` and a planned removal date.

- **Selenium accessibility tests migrated:** Updated `WebControlAccessibilityFrameworkWebTests` to call `RunAxeCheck(...)` and assert expected `TestException` for known failing axe pages.

## 1.3.5

### Updates

- **Mock data route support (Playwright):** Added consumer ready helpers to fulfill intercepted routes with generated payloads or standardized error payloads, including support for status, content type, headers, wrappers, and optional delay.

- **Mock data generation overloads (Domain):** Added default overloads for `GenerateMock<T>` and `GenerateMockMany<T>` with optional registry and generation configuration callbacks for simpler usage.

## 1.3.4

### Updates

- **`AuthorizationToken.cs` — Delegated Access Token Wrappers Added:**
  - New consumer-facing static class with raw-JWT and pre-formatted Bearer methods for all four delegated access token endpoints (Member Services Rep, Employer, Associated Member, Associated Medicaid CHIP Member).
  - All methods inject `Authorization`, `Ocp-Apim-Subscription-Key`, and `api-key` headers automatically, with optional overrides per call.
  - Added `throwOnFailure` parameter to all methods — when `false`, logs the error via `TestLogs.Log` and returns `string.Empty` instead of throwing a `TestException`.
  - Optional `suppressLogging`, `allowNullData`, and `displayUrls` flags threaded through to `ServiceRequest.Execute<T>`.

- **`AuthenticationSettings.cs` — Authorization SF Settings Added:**
  - Added `AUTHORIZATION_SVC_BASE_URL`, `AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY`, and `AUTHORIZATION_SVC_API_KEY`.

- **`OAuthToken.cs` — HTML Error Surface:**
  - When `id_token` is null or empty, the `TestException` message now includes `tokenDetails.html` if present, exposing B2C HTML error responses directly in test output.

- **`Encryption.cs` — `TryDecrypt` Moved:**
  - `TryDecrypt` centralized into `Encryption.cs`; returns the original value unchanged when decryption fails, supporting plain-text and encrypted values interchangeably.

- **`TestLogs.cs` — Null-Safe Fallback:**
  - `TestLogs.Log` now returns a no-op `BaseLog([])` fallback when accessed before `TestInitialize` runs, preventing `NullReferenceException` in `ClassInitialize` and `AssemblyInitialize` methods.

- **NuGet packages updated** — all non-major version bumps; no breaking changes for consumers:
  | Package | Version |
  |---|---|
  | `AwesomeAssertions` | 9.6.0 |
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.11 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.11 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.11 |
  | `Microsoft.Graph` | 6.5.0 |
  | `Microsoft.Identity.Web` | 4.14.2 |
  | `Microsoft.NET.Test.Sdk` | 18.9.0 |
  | `Microsoft.Playwright` | 1.62.0 |
  | `Microsoft.Playwright.MSTest.v4` | 1.62.0 |
  | `Selenium.Support` | 4.48.0 |
  | `Selenium.WebDriver` | 4.48.0 |
  | `ServiceStack` | 10.1.4 |
  | `System.Management` | 10.0.11 |
  | `System.Security.Cryptography.Xml` | 10.0.11 |

## 1.3.3

### Updates

- **`SalesForceToken.cs` — `GetSalesforceSidCookies` Added:**
  - New public method that runs Steps 1–4 of the Salesforce SAML flow and returns the authenticated `sid` session cookies, stopping short of the full `GetIdToken` six-step flow.
  - Includes a null/empty guard on `SalesForceSettings.SALES_FORCE_BASE_URL` before the Salesforce IDP request, throwing a descriptive `TestException` with resolution steps if the setting is missing.
  - Supports an optional `OAuthROPC` parameter; defaults to `SalesForceSettings` values when null.

- **`PlaywrightBase.cs` — `LoginSalesForce` and `LoginPostAuthRoute` Added:**
  - `LoginSalesForce`: Calls `SalesForceToken.GetSalesforceSidCookies` to obtain Salesforce session cookies, injects them into the Playwright browser context via `AddCookiesAsync`, then navigates to the specified URL — bypassing the Salesforce login page entirely.
  - `LoginPostAuthRoute`: Uses the ROPC flow via `OAuthToken.GetPostAuthRouteLoginDetailsROPC` to generate a pre-authenticated login URL and navigates directly to it, bypassing the interactive login UI.

- **`OAuthToken.cs` — `GetPostAuthRouteLoginDetailsROPC` Added:**
  - New method that obtains an access token and refresh token via ROPC, then constructs and returns a post-auth route login URL along with the user session details.

- **`FrameworkTestingSettings.cs` — `EMPLOYER_PLACE_URL` Added + Constructor Refactored:**
  - Added `EMPLOYER_PLACE_URL` static property.
  - Replaced the manual per-property `TryGetValue` assignments in the constructor with a `List<string>` of attribute names iterated via `ForEach` + `switch`, matching the pattern used by `DomainSettings.cs` and other settings classes.

## 1.3.2

### Updates
- **Framework Cleanup:**
 - Removed unused methods and obsolete code from the automation framework.
 - Created unit tests for DateTimeExtensions methods
 
## 1.3.1

### Updates

- **`SeleniumBase.cs` — `EnsureReportingEngineDirectoryPath` Refactored:**
  - Replaced the custom `Deploy\Run {timestamp}` directory logic with `Helper.GetPathFromFolderName("", @"Reporting\SummaryReports")`.

- **`ReportingEngine.cs` — Summary Report Output Path Restructured:**
  - Introduced `RunReportPath`, initialized once per test run as `Reporting\SummaryReports\SummaryReport_{timestamp}`.
  - Feature detail folders and the screenshots folder are now created under `RunReportPath` instead of `SummaryReportPath`.
  - The summary HTML file is written to `RunReportPath\SummaryReport_{timestamp}.html`, eliminating the doubled-path `IOException` caused by the previous `Split('_').Last()` filename logic.
  - Added a `Console.WriteLine` after the summary report is written, outputting the full file path.

## 1.3.0

### Bug Fixes

- **`EdgeDriverTypeInstance.cs` — Selenium Edge Driver Startup Under Enterprise `BrowserSignin=Force` Policy:**
  - The `BrowserSignin=2` (Force) GPO policy requires Edge to open with a valid signed-in profile. Pointing at the live `User Data\Default` directory caused a profile lock when other Edge windows were open (`session not created: Chrome instance exited`), and pointing at an empty temp dir triggered the profile picker or a bare-shell window with no URL bar.
  - **Profile copy strategy:** The live `Default` profile directory is now copied into a uniquely-named subdirectory inside a per-session temp user data dir (`%TEMP%\SeleniumTests\{timestamp}_{guid}`). The copy carries the account identity Edge needs to resolve the WAM/Entra token, satisfying `BrowserSignin=Force` without the sign-in picker. The live profile is never locked.
  - **`Local State` patching:** The live `Local State` file is copied into the temp user data dir with `last_used` patched to point at the copied profile directory name, preventing the multi-profile picker from appearing on startup.
  - **Session restore suppression (`SuppressSessionRestore`):** The copied profile's `Preferences` file has `restore_on_startup` set to `1` (new tab page) and `startup_urls` cleared. Without this, the live profile's session-restore setting races with test navigation and causes hangs on `file://` URIs.
  - **Shutdown delay fix:** Added `--disable-background-mode`, `--disable-extensions`, and `--disable-plugins` to prevent Edge from flushing sync data, extension state, and plugin teardown on `Quit()`, which was adding ~20 seconds to browser shutdown on copied profiles.
  - **Flag cleanup:** Removed flags that stripped the browser UI chrome on enterprise Edge 150 (`--disable-component-extensions-with-background-pages`, `--no-service-autorun`, `--disable-default-apps`, `--disable-background-networking`), which caused Edge to open as a bare shell ("Microsoft Edge" text only) and then close immediately.
  - **Merged `--disable-features`:** Combined `msEdgeDevToolsToaster` and `msSmartScreenProtection` into a single comma-separated `--disable-features` argument — Edge ignores all but the last occurrence when multiple flags are supplied.
  - **Temp dir cleanup:** `_tempUserDataDir` is stored as a static field and deleted at the start of each new session via `CleanupOrphanedDriverProcesses`, mirroring Playwright's isolated profile disposal pattern.

- **`SeleniumBase.cs` — `SetBrowserWindow` Simplified:**
  - Removed the 10-attempt poll loop and `Thread.Sleep` workaround that were added to handle the transient "Browser window not found" error caused by the now-resolved bare-shell window issue.
  - Removed the `about:blank` pre-navigation that was added to `EdgeDriverTypeInstance.Create()` for the same reason.
  - Added `EnsureReportingEngineDirectoryPath()` called inside `InitializeSeleniumBase` before `ReportingEngine` is constructed.
  - `ReportingEngine.CreateSummaryReportFolder` uses a regex that expects a `\Deploy\` segment in the path (designed for Azure DevOps agents). On local runs where no `\Deploy\` segment exists, the regex produced an empty parent and the folder name became the full absolute path, resulting in an invalid doubled path like `C:\...\SummaryReport_C:\...` and an `IOException` on directory creation.
  - The fix detects when the path lacks a `\Deploy\` segment and constructs a valid `{outputDir}\Deploy\Run {timestamp}` path, assigning it to `SeleniumSettings.SELENIUM_TEST_RESULTS_DIRECTORY_INFO`. Azure DevOps runs are unaffected as the path already contains `\Deploy\`.
  - Uses `this.GetType().Assembly.Location` to resolve the consumer's test assembly output directory.

- **`SeleniumBaseTest.cs` — `ResetBrowser` Cleanup:**
  - Replaced the pattern of opening a new `about:blank` tab, closing all original handles, and switching to the blank tab with a simpler approach: close extra handles directly (starting from the second), then switch back to the first handle.
  - The new `about:blank` tab is no longer opened, eliminating the stale tab left open after the last test in a run.
  - Added a live `WindowHandles` check before each `Close()` call to skip handles that already closed themselves during a test, preventing the 20-second Edge timeout on stale window handles.
  - Early return when `handles.Count is 1` — no cleanup needed for single-tab tests.

## 1.2.2

### Updates

- **`ServiceRequestExtensions.cs` — Null Guard + Diagnostic Error Wrapping:**
  - Added a null guard at the top of the internal send path: if `ServiceRequest.BaseUrl` is null or empty, a `TestException` is thrown immediately with method, route, and troubleshooting steps before any HTTP call is attempted.
  - Both the `HttpClient` path and the `JsonApiClient` path now wrap their send calls in `try/catch`, rethrowing as `TestException` with structured details: method, full URL, exception type/message, and troubleshooting steps.

- **`ReportingSettings.cs` — Refactored to Use Attributes:**
  - Replaced the manual per-property `TryGetValue` assignments in `SetRunSettings` with a `List<string>` of attribute names iterated via `ForEach` + `switch`, matching the pattern used by other settings classes.
  - Removed null/empty validation throws for `REPORTING_AUTOMATION_DB_USERNAME` and `REPORTING_AUTOMATION_DB_PASSWORD` from both `SetRunSettings` and `SetAppSettings`.

- **`SeleniumBase.cs` — Null-Safe `ApplicationBaseUri` Initialization:**
  - `ExposeTestSettings` now checks `DomainSettings.URL` before constructing `ApplicationBaseUri`.
  - If `URL` is null or empty, a `[WARNING]` is written to console describing which `.runsettings` parameter is missing, and `ApplicationBaseUri` falls back to `http://localhost` instead of throwing a `UriFormatException`.

- **Null Error Handling Tests — `ThrowsExactlyAsync` + Renamed Methods:**
  - Replaced `try/catch` blocks with `Assert.ThrowsExactlyAsync<TestException>` across `Upmc.Automation.Api.Tests`, `Upmc.Automation.Playwright.Tests`, and `Upmc.Automation.Selenium.Tests` null error handling test classes.
  - Api.Tests uses a `MsAssert` alias (`using MsAssert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert`) to resolve the `AwesomeAssertions` global using conflict.
  - All test methods renamed to follow the `Action_Condition_Outcome` convention:

    | Project | Old Name | New Name |
    |---|---|---|
    | Api.Tests | `NullRunsettingsApiErrorHandlingTest` | `ExecuteRequest_WithNullBaseUrl_ThrowsTestException` |
    | Api.Tests | `NullNullNull` | `GetAccessTokenROPC_WithNullOAuthSettings_ThrowsTestException` |
    | Playwright.Tests | `NullRunsettingsPlaywrightErrorHandlingTest` | `NavigateHomeAndVerifyBanner_WithNullRunsettings_Succeeds` |
    | Playwright.Tests | `NullRunsettingsPlaywrightErrorHandlingPostAuthTest` | `GetPostAuthLoginDetails_WithNullRunsettings_ThrowsTestException` |
    | Selenium.Tests | `NullRunsettingsSeleniumErrorHandlingTest` | `FindDisabledElement_WithNullRunsettings_DoesNotThrow` |

- **NuGet Package Updates (`Directory.Packages.props`):**

  | Package | Old | New |
  |---|---|---|
  | `Appium.WebDriver` | 8.2.0 | 8.3.0 |
  | `ExcelDataReader` | 3.8.0 | 3.9.0 |
  | `ExcelDataReader.DataSet` | 3.8.0 | 3.9.0 |
  | `Microsoft.AspNetCore.JsonPatch` | 10.0.8 | 10.0.9 |
  | `Microsoft.AspNetCore.WebUtilities` | 10.0.8 | 10.0.9 |
  | `Microsoft.Extensions.Caching.Memory` | 10.0.8 | 10.0.9 |
  | `Microsoft.Graph` | 6.1.0 | 6.2.0 |
  | `Microsoft.Identity.Web` | 4.9.0 | 4.11.0 |
  | `Microsoft.NET.Test.Sdk` | 18.5.1 | 18.7.0 |
  | `Microsoft.Playwright` | 1.60.0 | 1.61.0 |
  | `Microsoft.Playwright.MSTest.v4` | 1.60.0 | 1.61.0 |
  | `MimeKit` | 4.16.0 | 4.17.0 |
  | `Polly` | 8.6.6 | 8.7.0 |
  | `Selenium.Support` | 4.43.0 | 4.45.0 |
  | `Selenium.WebDriver` | 4.43.0 | 4.45.0 |
  | `ServiceStack` | 10.0.6 | 10.0.8 |
  | `System.Management` | 10.0.8 | 10.0.9 |

## 1.2.1

### Updates

- **`Helper.cs` — New `TimeAction` Timing Helpers:**
  - Added `TimeAction(string description, Func<Task> action)` — times any async void-style action and logs the duration with a scaled unit: milliseconds below 1 s, seconds below 1 m, and `{m}m {s}s` above 1 minute.
  - Added generic overload `TimeAction<T>(string description, Func<Task<T>> action)` — same timing and logging, but returns the value produced by the delegate so callers do not lose their return value when wrapping an existing `async Task<T>` method.
  - Both overloads use `Stopwatch` and write a single `Info` log line in the format: `{description} completed in {duration}`.

- **`IPageActionExtensions.cs` — `GroupAction` Scaled Duration Logging:**
  - `GroupAction(string, Func<Task>)` now delegates to `Helper.TimeAction(...)` so every Playwright trace group automatically reports how long the enclosed action took.
  - Duration is formatted with the same scaled unit rules introduced in `Helper.TimeAction` (ms / s / m).

- **`IPageWaitingExtensions.cs` — Full `TimeAction` Instrumentation:**
  - Every wait helper in the file is now wrapped with `Helper.TimeAction(...)` or `Helper.TimeAction<T>(...)` so its total elapsed time is logged on completion.
  - The description passed to `TimeAction` explains *why* the wait is running (what condition is being waited for), making slow or hanging waits immediately diagnosable in test output without reading source code.
  - Methods that return `IResponse?` use the generic `Helper.TimeAction<IResponse?>` overload so the response value is preserved through the timing wrapper.
  - Existing `GroupStart`/`GroupEnd`, `TestException`, and timeout-error message behavior is **unchanged** — timing is additive only.
  - Summary of descriptions logged per method:

    | Method | What the log explains |
    |---|---|
    | `WaitForLocatorState` | Which locator and target state triggered the wait |
    | `RunAndWaitForResponse` (URL) | Which URL pattern the test was waiting for a network response from |
    | `RunAndWaitForResponse` (predicate) | That a custom predicate was used to match the response |
    | `WaitForURL` | Which URL regex the page navigation was expected to reach |
    | `WaitForAll` | Which locator group and target state was polled across all matched elements |
    | `WaitForCompletePageToLoad` | That DOM readiness + jQuery idle + Angular idle checks were chained |
    | `WaitForDomToLoad` | That `document.readyState === 'complete'` was being evaluated |
    | `WaitForJQueryToLoad` | That `jQuery.active === 0` was being evaluated (AJAX idle check) |
    | `WaitForAngularToLoad` | That `$http.pendingRequests.length === 0` was being evaluated |
    | `WaitForLoadState` | Which Playwright `LoadState` or app-indicator state was targeted |
    | `WaitForPageToLoad` | That all app loading indicators (spinners, bars, overlays) were being checked |
    | `WaitForLoggingInToBeHidden` | That the OAuth `'Logging in...'` heading disappearing confirms auth redirect completion |

- **`ServiceRequestExtensions.cs` — Diagnostics Improvements:**
  - Added an inline comment above `new HttpRequestMessage(HttpMethod.Post, requestUrl)` explaining why the method must always use POST (request body is required by the target endpoint; switching to GET drops the body and causes authentication failures).
  - Status code logging now includes both the numeric code and the enum description (e.g. `404 NotFound`) for faster triage without needing to cross-reference HTTP spec tables.

## 1.2.0

### Updates

- **LaunchDarkly — New Typed Extension Methods (`FeatureFlagExtensions`):**
  - Replaced the former ad-hoc LaunchDarkly helpers with a fully typed, environment-aware extension API built on `FeatureFlag` and `FeatureFlagResponse` models.
  - All methods call `GET /api/v2/flags/{projectKey}/{flagKey}` and evaluate the result against the environment key supplied on the `FeatureFlag` instance.
  - **Evaluation order** mirrors LaunchDarkly's own rule engine:
    1. If `env.on = false` → serve `offVariation` immediately.
    2. If any prerequisite flag's `fallthrough.variation` does not match the required variation → serve `offVariation`.
    3. Otherwise → serve `fallthrough.variation` (the live environment-scoped value).
  - **New extension methods on `FeatureFlag`:**

    | Method | Description |
    |---|---|
    | `GetFeatureFlag()` | Fetches the raw `FeatureFlagResponse` from the LaunchDarkly API. |
    | `IsFlagOn()` | Returns `true` when `env.on = true` for the configured environment. |
    | `IsFlagOff()` | Logical inverse of `IsFlagOn`. |
    | `GetBoolValue()` | Returns the served boolean variation value. |
    | `GetStringValue()` | Returns the served string variation value. |
    | `GetIntValue()` | Returns the served integer variation value. |
    | `GetJsonValue<T>()` | Deserializes the served JSON variation value into `T`. |

  - All value-getter methods accept a `defaultValue` parameter that is returned — with a structured `Warning` log — when any error occurs (API failure, missing environment, out-of-range index, deserialization failure).
  - Structured `Info` logging at every evaluation decision point (flag is off, prerequisite check, prerequisite met/not met, resolved variation name and value).
  - `GetJsonValue<T>` reads directly from the raw HTTP response body (`featureFlag.Content`) via `System.Text.Json.JsonDocument` instead of the ServiceStack-deserialized model, because ServiceStack encodes nested JSON objects as JSV in `object`-typed fields.

- **LaunchDarkly — New `FeatureFlagOverride` Request Header Support (`SetFeatureFlagOverrideHeader`):**
  - New extension method on `ServiceRequest` that injects the `ITPA-Feature-Flag-Overrides` header.
  - Accepts a `Dictionary<string, object>` of flag keys to override values (supports `bool`, `int`, `string`).
  - Allows automated tests to override flag evaluations at the service layer without changing LaunchDarkly configuration.

---

### ⚠️ Breaking Changes — LaunchDarkly Migration Guide

The previous approach used `Execute<dynamic>` with manual response parsing on `LaunchDarklySharedSteps`. That class has been removed. Migrate all usages to the new `FeatureFlagExtensions` API.

#### Before (old pattern — removed)

```csharp
// Required manual HTTP calls, dynamic parsing, and no environment awareness
var response = await request.Execute<dynamic>();
var isOn = (bool)response.Result.Data.environments.ci.on;
var value = (int)response.Result.Data.environments.ci.fallthrough.variation;
```

#### After (new pattern)

```csharp
using Upmc.Automation.Api.LaunchDarkly;
using Upmc.Automation.Api.LaunchDarkly.Extensions;

// ProjectKey and Environment default to LaunchDarklySettings values when not set
var flag = new FeatureFlag
{
    FlagKey = "my-feature-flag",
    ProjectKey = "my-project",   // optional — defaults to LAUNCH_DARKLY_PROJECT_NAME
    Environment = "ci"           // optional — defaults to LAUNCH_DARKLY_ENVIRONMENT_KEY
};

// On/off state
bool isOn  = await flag.IsFlagOn();
bool isOff = await flag.IsFlagOff();

// Typed values — each accounts for env.on, prerequisites, and fallthrough automatically
bool   boolVal = await flag.GetBoolValue();
string strVal  = await flag.GetStringValue();
int    intVal  = await flag.GetIntValue();

// JSON variation — deserialize into your own model
MyConfig cfg = await flag.GetJsonValue<MyConfig>();

// Raw response (if you need the full payload)
FeatureFlagResponse raw = await flag.GetFeatureFlag();
```

---

### Configuring LaunchDarkly via `.runsettings`

All LaunchDarkly settings are read from your `.runsettings` file under the `<TestRunParameters>` section. Add or update the following keys:

```xml
<TestRunParameters>
  <!-- Required: REST API key for LaunchDarkly (from Account Settings > Authorization) -->
  <Parameter name="LAUNCH_DARKLY_API_KEY" value="api-xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" />

  <!-- Required: Base URL for the LaunchDarkly REST API v2 -->
  <Parameter name="LAUNCH_DARKLY_API_URL" value="https://app.launchdarkly.com/api/v2/" />

  <!-- Required: Your LaunchDarkly project key (visible in the URL: /projects/{projectKey}) -->
  <Parameter name="LAUNCH_DARKLY_PROJECT_NAME" value="my-project-key" />

  <!-- Required: Default environment key used when FeatureFlag.Environment is not set explicitly -->
  <!-- Common values: ci, staging, production -->
  <Parameter name="LAUNCH_DARKLY_ENVIRONMENT_KEY" value="ci" />

  <!-- Optional: Human-readable environment name used in log output -->
  <Parameter name="LAUNCH_DARKLY_AUTOMATION_ENVIRONMENT_NAME" value="Dev" />
</TestRunParameters>
```

> **Note:** `FeatureFlag.ProjectKey` defaults to `LAUNCH_DARKLY_PROJECT_NAME` and `FeatureFlag.Environment` defaults to `LAUNCH_DARKLY_ENVIRONMENT_KEY` when not set on the instance. You only need to set them explicitly when overriding per-test.

## 1.1.14

### Updates

- **Playwright Waiting Layer — New Extension Files and Unified Dispatcher:**
  - **Introduced `IPageWaitingExtensions.cs`** as the canonical home for all Playwright wait helpers, extracted and expanded from the former `IPageExtensions.cs`:
    - All methods accept `failOnTimeout` and `timeoutInSeconds`; on failure, structured `TestException` messages include the triggering URL, selector, and current page URL so failures are immediately attributable
  - **Introduced `IPageActionExtensions.cs`** as a unified `RunAndWait` dispatcher:
    - Core overload accepts `WaitingOptions` and dispatches to the matching wait helper, threading `description`, `loadState`, `locator`, `waitForSelectorState`, `urlOrPredicate`, `responseStatus`, `timeoutInSeconds`, and `failOnTimeout` through to the underlying method
    - Convenience shortcut overloads for the most common network-wait patterns: `RunAndWait(action, urlOrPredicate)` → `WaitForResponse` and `RunAndWait(action, urlOrPredicate, responseStatus)` → `WaitForResponseStatus`
    - Every overload has a matching sync `Action` variant for non-async callers
  - **Introduced `WaitingOptions` flags enum** (moved from `Models/` to `Enums/` and fully rewritten):
    - Values: `WaitForPageToLoad = 0` (default), `WaitForCompletePageToLoad = 1`, `WaitForDomToLoad = 2`, `WaitForLoadState = 4`, `WaitForLocatorState = 8`, `WaitForLoggingIn = 16`, `WaitForResponse = 32`, `WaitForResponseStatus = 64`, `WaitForUrl = 128`, `Default = WaitForPageToLoad`
    - Each value maps directly to its `IPageWaitingExtensions` method in both the enum documentation and the dispatcher switch
  - **Removed `Models/WaitingOptions.cs` and `Models/PageObjectOptions.cs`** — superseded by the new enum and the inline optional parameters pattern

- **`PageBase.cs` — Sync `Action` Overload for `NewPageObject`:**
  - Added `NewPageObject<T>(Action action, ...)` overload so page objects can call `NewPageObject` with synchronous actions without wrapping them manually in `Task.CompletedTask`
  - Mirrors all optional parameters of the existing async overload: `WaitingOptions`, `LoadState`, `ILocator`, `WaitForSelectorState`, `url`, `timeoutInSeconds`

- **`ILocatorExtensions.cs` — `Click` and `LocatorByAttributeValue`:**
  - `Click` now defaults to `WaitingOptions.WaitForLocatorState` so the locator is confirmed visible before and after the click without requiring callers to pass options explicitly
  - Added `LocatorByAttributeValue(attribute, selector, nth)` — returns a scoped locator using the CSS `[attribute="value"]` pattern with an optional zero-based index for multi-match scenarios

- **New `ILocatorTableExtensions.cs` — ag-Grid Table Reading Utilities:**
  - Extension methods on `ILocator` for reading ag-Grid tables into strongly-typed models (`TableDetails`, `TableHeader`, `TableRow`, `TableColumn`)
  - Handles both layout zones: pinned-left columns and center scrollable columns
  - Waits for any `"Loading..."` overlay to clear before reading cell data
  - `GetAllTableDetails()` — reads all headers and rows in one call
  - `GetTableViewButtonByOption()` — resolves view-toggle buttons in the coral-table-header toolbar above the grid
  - Resolves the correct interactive child element per cell type (button, checkbox, span)

- **`TaskEx.cs` — Two New Generic `WaitUntil` Overloads:**
  - `WaitUntil<T>(getValue, condition, pollIntervalMs, timeoutMs)` — polls `getValue` on the ThreadPool until `condition` returns `true` or timeout elapses; returns the final polled value or `default`
  - `WaitUntil<T, TResult>(getValue, condition, onSuccess, pollIntervalMs, timeoutMs)` — same polling loop but invokes an `onSuccess` delegate when the condition is met and returns its result, allowing the caller to return a different type than the polled value
  - Both overloads use `CancellationTokenSource` + `Task.WhenAny` for clean cancellation and do not block the thread pool

- **`StringExtensions.cs` — `IsWithinAcceptablePercentage` for Performance Assertions:**
  - New extension on `string` for comparing a before/after metric against a maximum acceptable percentage increase
  - Structured log output on both pass and fail: label, before, after, calculated change (with directional `+`/`-` formatting), and limit
  - Distinguishes assertion failures (`AssertFailedException`) from unexpected calculation errors (`Exception`) via nested try/catch so CI logs are unambiguous

- **`DomainSettings.cs` — New Settings Properties and Improved `SetSharedSettings` Loading:**
  - New properties: `AUTOMATION_ENVIRONMENT_NAME`, `REPOSITORY_NAME`, `SWAGGER_URL`, `TOKEN_URI`, `URL`
  - `ENABLE_OBSERVED_NAVIGATION_RECORDER` added (opt-out, defaults to `true`) alongside the existing `ENABLE_OBSERVED_CALLS_RECORDER` and `ENABLE_OUTPUT_LOGS`
  - `SetSharedSettings` now uses an explicit allowlist of attribute names and a `ForEach` + `switch` pattern; unrecognised `.runsettings` parameters are silently ignored, and adding a new setting is a two-step process (add the string to the list, add a case to the switch)

- **`ObservedCallsRecorder` and `ObservedNavigationsRecorder` — Environment-Aware Output Files:**
  - Both recorders now include `EnvironmentName` (sourced from `DomainSettings.AUTOMATION_ENVIRONMENT_NAME`) in their raw JSON payload
  - Output file names are now environment-qualified when the setting is present: `observed_calls.{env}.raw.json` / `observed_navigations.{env}.raw.json`; fall back to the unqualified names when the setting is absent

## 1.1.13

### Updates

- **Playwright Navigation Recorder (`ObservedNavigationsRecorder`):**
  - Removed flawed test-case ID attribution (via `AsyncLocal`) that consistently produced `UnknownTestCase` in `observed_navigations.raw.json` under MSTest parallel async execution
  - Added `about:blank` filtering to exclude browser-internal navigations from recorded artifacts

- **Framework as Living Documentation:**
  - Enhanced `PageBase.cs`, `PlaywrightBase.cs`, `LaunchPersistentContextTests.cs`, and `LoginPlaywrightTests.cs` with comprehensive XML docs and inline comments explaining the "why" behind navigation recording, tracing, persistent contexts, OAuth/ROPC flows, performance monitoring, and accessibility testing
  - New developers can understand Playwright patterns and test lifecycle without needing external documentation

- **Improved Error Handling in `TestException`:**
  - Fixed constructor bug where a generic `Exception` was thrown instead of the `TestException` itself, which broke type checking and stack traces
  - Added inner exception constructor overload to preserve original exception chain when wrapping errors
  - Implemented serialization constructor properly (was previously throwing `NotImplementedException`)
  - Extracted message formatting into a static `FormatMessage()` helper

- **API Result Handling Improvements (`Result<T>`):**
  - Added `text/plain` as a raw content response type to prevent `ArgumentNullException` on plain-text endpoints (e.g., `/api/Public/ping` returning `"pong"`)
  - Added `Content-Length: 0` check to gracefully handle empty 200 OK responses (common for PATCH/PUT/DELETE operations)
  - Added detailed comments to the `switch` statement explaining all null-data conditions

- **Fixed HTTP Method Override in `ServiceRequestExtensions`:**
  - `SendRequest()` was hardcoded to `HttpMethod.Post` when using the `HttpClient` path (triggered by `Json`, form-urlencoded, or string `DataObject`), ignoring the configured `Method` on `ServiceRequest`
  - Now correctly maps the request's `Method` enum to the corresponding `HttpMethod`

- **Added `AdhocServiceTests` for Local API Debugging:**
  - New test class with `⚠️ LOCAL DEBUGGING ONLY` documentation, pre-PR cleanup checklist, and usage example
  - Test method body resets to a no-op placeholder to prevent credentials or environment-specific data from being committed

- **Prevented Persistent Context Tests from Running in CI/CD:**
  - `LaunchPersistentContextTests.TestInitialize()` now marks tests as Inconclusive when `DomainSettings.IS_AGENT` is true, preventing profile locking and parallel execution conflicts in Azure DevOps pipelines

## 1.1.12

### Updates
- **Comprehensive Documentation Enhancement for OAuth and Salesforce Authentication:**
  - **Enhanced `OAuthToken.cs` with extensive living documentation:**
    - Added detailed XML documentation for all public and internal methods with:
      - Complete parameter descriptions with real-world examples and formats
      - Detailed return value documentation explaining all possible response types
      - `<remarks>` sections explaining OAuth flows, use cases, and security considerations
      - Step-by-step flow descriptions for multi-step authentication processes
    - Enhanced `GetPostAuthRouteLoginDetailsROPC()` with 5-step process explanation and query parameter purposes
    - Improved `GetIdTokenFromSelfAssertedConfirmedROPC()` with multi-step B2C authentication context
    - Added comprehensive documentation to `SetFromSelfAssertedConfirmedROPC()` with 9-step breakdown:
      - Detailed inline comments explaining CSRF tokens, state properties, and cookie chaining
      - Documented purpose of each cookie chain combination for session state maintenance
    - Enhanced token retrieval methods (`GetAccessTokenROPC`, `GetRefreshTokenROPC`, `GetIdTokenROPC`) with:
      - Token type explanations (access, refresh, ID token differences)
      - Token lifetime and usage guidelines
      - Security remarks about token handling
    - Improved `GetOAuthTokenROPC()` with complete `OAuthTokenDetails` property breakdown and security warnings
    - Enhanced `GetOAuthTokenAuthorizeROPC()` explaining its role in multi-step B2C flows with HTML/cookie responses
    - Documented `GetSelfAssertedROPC()` and `GetSelfAssertedConfirmedROPC()` with SAML flow context
    - Enhanced `GetSamlpSsoAssertionsConsumerROPC()` with SAML federation explanation and IDP integration details
    - Improved client credentials methods with service-to-service authentication guidance and security best practices
    - Enhanced core `GetOAuthToken()` method with:
      - Complete parameter documentation with examples
      - Detailed return value breakdown for different response types
      - Comprehensive remarks explaining response handling logic
      - Inline comments explaining binary decoding, HTML responses, JSON responses, and error handling
      - Four distinct response case documentation (JSON, HTML, binary, errors)

  - **Enhanced `OAuthROPC.cs` with comprehensive Azure AD B2C documentation:**
    - Added detailed class-level documentation explaining:
      - ROPC flow overview and OAuth 2.0 RFC 6749 compliance
      - Use cases for simple and complex Azure AD B2C flows
      - Security warnings about ROPC usage in production
    - Enhanced all property documentation with:
      - Detailed explanations with real-world context
      - Azure portal navigation guidance (where to find values)
      - Format examples and validation notes
      - Security best practices for sensitive properties
    - Improved `GetOAuthTokenROPC()` with comprehensive token request flow explanation
    - Enhanced `GetOAuthTokenAuthorizeROPC()` with authorization flow details and HTML response handling
    - Documented `GetSelfAssertedROPC()` with self-assertion step explanation and parameter purposes
    - Enhanced `GetSelfAssertedConfirmedROPC()` with confirmation step details and cookie chain requirements
    - Improved `GetSamlpSsoAssertionsConsumerROPC()` with SAML federation integration details
    - Enhanced `BuildQueryParams()` with:
      - Comprehensive explanation of all 8 query parameter types
      - Inline comments explaining every parameter in each type
      - Flow context for when each parameter set is used
      - Security notes about nonce, CSRF protection, and ROPC risks
      - Real-world scenario descriptions

  - **Enhanced `OAuthClientCredentials.cs` with comprehensive service authentication documentation:**
    - Added detailed class-level documentation explaining:
      - OAuth 2.0 client credentials flow (RFC 6749 section 4.4)
      - Use cases: daemon apps, background services, automated testing, DevOps pipelines
      - Security best practices: Key Vault, secret rotation, certificate alternatives
      - Token characteristics: no refresh/ID tokens, 1-hour lifetime
    - Enhanced property documentation with:
      - `TenantId`: Azure portal location, GUID format, multi-tenant notes
      - `Scope`: Detailed `.default` scope explanation, common examples, admin consent requirements
      - `ClientId`: Public identifier distinction, safe for logging
      - `ClientIdSecret`: Extensive security warnings, best practices, rotation guidance, Azure portal navigation
    - Improved `GetOAuthTokenClientCredentials()` with:
      - Complete 5-step flow explanation
      - Detailed return value documentation (what IS and IS NOT returned)
      - URL format documentation
      - Inline comments explaining each parameter's OAuth purpose
    - Enhanced `CheckOAuthClientCredentials()` with:
      - 5-point validation checklist
      - Troubleshooting guidance for common configuration issues
      - Error aggregation explanation

  - **Enhanced `SalesForceToken.cs` with comprehensive SAML authentication documentation:**
    - Added extensive class-level documentation explaining:
      - Salesforce as SAML IDP, Azure AD B2C as SAML SP architecture
      - Complete 6-step authentication flow overview
      - Use cases: automated testing, integration testing, DevOps pipelines
      - Security considerations and SAML dependencies
    - Enhanced `GetSalesforceToken()` core method with:
      - Detailed response type handling (binary, HTML, JSON, errors)
      - Binary decoding explanation (8-bit chunks to UTF-8)
      - Cookie management documentation
      - Inline comments explaining each response case
    - Improved `GetIdToken()` with:
      - Two-configuration approach explanation (Salesforce + B2C trust framework)
      - SAML architecture overview (IDP vs SP roles)
      - Default configuration sources documentation
    - **Completely rewrote `RunSalesForceLogin()` documentation with:**
      - Comprehensive 6-step SAML flow documentation with visual separators (═══)
      - Each step includes:
        - Endpoint URL and HTTP method
        - Purpose and role in the authentication flow
        - What is received and what is extracted
        - Why the step is necessary
      - Key artifacts explained: StateProperties, SAMLRequest, SAMLResponse, InResponseTo, cookies
      - SAML protocol details: HTTP-POST binding, RelayState, correlation IDs
      - **Added comprehensive validation for all string extractions with detailed error messages:**
        - `stateProperties` validation with B2C policy configuration troubleshooting
        - `samlRequest` validation with SAML federation setup guidance
        - `app` parameter validation with Salesforce connected app configuration details
        - `inResponseTo` validation with SAML processing troubleshooting
        - `startUrl` two-stage validation (IndexOf check + substring validation)
        - `samlResponse` validation with authentication failure diagnostics
        - `idToken` validation with B2C policy and SAML validation troubleshooting
        - All validations include:
          - Clear step identification (STEP X FAILED)
          - Expected delimiters and extraction logic
          - Actual response data preview (HTML length, URL values)
          - Common failure causes as bullet points
          - Actionable troubleshooting guidance
    - Enhanced individual step methods (`RunIdpEndpointHttpPost`, `RunIdpLogin`, `RunSalesForce`, `RunSalesForcePassword`) with:
      - Step number identification (e.g., "Step 2 of 6")
      - SAML protocol details (binding types, RelayState purpose)
      - Parameter explanations for every query parameter
      - Flow position context
    - Documented `RunSalesForcePassword()` with:
      - Comprehensive Salesforce login parameter catalog (20+ parameters)
      - Parameter categories: core auth, session/navigation, client environment, security
      - ROPC security warning for test-only usage
      - Parameter purpose explanations

- **Framework Testing Infrastructure Documentation:**
  - **Enhanced `SelfAssertedSignInNameTests.cs` with detailed framework testing context:**
    - Added comprehensive comments to `TestClassInitialize()` explaining:
      - Consumer usage: framework users only need `.runsettings` file configuration
      - Framework testing context: why manual AuthenticationSettings population is required
      - Clear distinction between framework infrastructure and consumer usage patterns
      - TL;DR guidance: "ignore this code when using the framework in your projects"
    - Documented variable group access differences between framework repo and consumer teams
    - Explained automatic settings loading for consumer teams vs manual setup for framework testing
    - Added visual separators (═══) for clear section identification

- **Settings Management Enhancements:**
  - **Updated `FrameworkTestingSettings.cs` with improved organization:**
    - Added new Health Plan URL properties:
      - `HP_SVC_URL`: Health Plan Service URL
      - `HP_ADMIN_SVC_URL`: Health Plan Admin Service URL
      - `HP_WEB_URL`: Health Plan Web URL
    - **Alphabetized all properties in ascending order** for improved maintainability
    - **Alphabetized constructor initialization in ascending order** matching property order
    - Excluded new HP URLs from `SiteList` as requested (not random test sites)
    - Added comprehensive class-level comments explaining framework-specific test setup

### Bug Fixes & Reliability

- **Critical SAML Authentication Flow Validation:**
  - **Added fail-fast validation for all nullable string extractions in `RunSalesForceLogin()`:**
    - Prevents null reference exceptions in multi-step flows by validating extraction results immediately
    - All 7 string extractions now validated: `stateProperties`, `samlRequest`, `app`, `inResponseTo`, `startUrl`, `samlResponse`, `idToken`
    - Each validation includes detailed error context for rapid troubleshooting:
      - HTML response previews (first 500 characters)
      - URL values showing actual vs expected format
      - Common failure causes specific to each step
      - Actionable guidance for fixing configuration issues
    - Significantly improves debugging experience for SAML authentication failures
    - Error messages now point directly to specific step and likely cause instead of generic null reference exceptions

### Developer Experience Improvements

- **Living Documentation as Code:**
  - All authentication methods now serve as comprehensive living documentation
  - OAuth, ROPC, Client Credentials, and SAML flows fully explained in code
  - New developers can understand complex authentication flows without external documentation
  - Inline comments provide educational context about security tokens, session management, and protocol details
  - Framework users can reference method documentation for implementation examples

- **Enhanced Troubleshooting:**
  - Common failure scenarios documented in remarks sections
  - Error messages include specific Azure portal locations for configuration verification
  - Security best practices integrated into documentation
  - Clear distinction between test and production usage patterns

## 1.1.11

### Updates

- **Fixed DateTime serialization issue after .NET 10 upgrade**
 - Updated `ServiceRequestExtensions` to properly serialize `DataObject` using `JsonConvert.SerializeObject`
 - Added ISO 8601 DateTime serialization settings:
   - `DateFormatHandling = IsoDateFormat`
   - `DateTimeZoneHandling = Utc`
 - Resolved issue where DateTime values were being serialized in WCF `/Date(...)\/` format
 - Added regression tests for ServiceRequest serialization

## 1.1.10

### Updates

- **Updated NuGet package references to latest stable versions:**
  - Microsoft.AspNetCore.JsonPatch.10.0.8
  - Microsoft.AspNetCore.WebUtilities.10.0.8
  - Microsoft.Extensions.Caching.Memory.10.0.8
  - Microsoft.Playwright.1.60.0
  - Microsoft.Playwright.MSTest.v4.1.60.0
  - MSTest.TestAdapter.4.2.3
  - MSTest.TestFramework.4.2.3
  - System.Management.10.0.8
  - This maintenance release ensures compatibility, security, and access to the latest bug fixes and performance improvements.
  - All package updates maintain compatibility with .NET 10 target framework.
  - No breaking changes introduced; all existing functionality preserved.

## 1.1.9

### Updates

- **Added SalesForce SAML-Based OAuth Authentication Integration:**
  - **Introduced new `SalesForceToken` class** for multi-step SAML authentication flows with SalesForce:
    - Implemented `GetIdToken()` public method for simplified token acquisition using ROPC flow
    - Created private `RunSalesForceLogin()` orchestration method to handle 6-step authentication process:
      - Step 1: Azure B2C OAuth authorization request
      - Step 2: SalesForce IDP endpoint HTTP POST with SAML request
      - Step 3: SalesForce redirect handling
      - Step 4: SalesForce password authentication
      - Step 5: IDP login with cookies to obtain SAML response
      - Step 6: Trust Framework assertion consumer to extract ID token
    - Added `BuildQueryParams()` method with `SalesForceQueryParamsType` enum for centralized parameter management
    - Implemented helper methods: `RunIdpEndpointHttpPost`, `RunIdpLogin`, `RunSalesForce`, `RunSalesForcePassword`
    - Fixed critical bug where `GetSalesforceToken` method ignored the `method` parameter and always used POST

  - **Enhanced `OAuthROPC` class** with SalesForce SAML support:
    - Added `GetSamlpSsoAssertionsConsumerROPC()` method for SAML assertion consumer flow
    - Added `SamlpSsoAssertionsConsumerROPC` enum value to `OAuthQueryParamsType`
    - Extended `BuildQueryParams()` to support `samlResponse` parameter for SAML flows
    - Method properly sends `RelayState` and `SAMLResponse` with B2C session cookies

  - **Created new `SalesForceSettings` configuration class:**
    - Added 13 static properties for SalesForce and Trust Framework OAuth settings:
      - `SALES_FORCE_OAUTH_ROPC_*` (APPLICATION_ID, BASE_URL, CLIENT_ID, POLICY_NAME, PROMPT, REDIRECT_URL, SCOPE, TENANT_ID, USER_NAME, USER_PASSWORD)
      - `SALES_FORCE_URL`, `SALES_FORCE_FILE_URL`
      - `TRUST_FRAMEWORK_OAUTH_ROPC_*` (BASE_URL, POLICY_NAME, TENANT_ID)
    - Supports initialization via properties dictionary or `OAuthROPC` object
    - All properties alphabetically organized for maintainability

  - **Updated `ApiSettingsToApply` enum:**
    - Added `SalesForce = 16` flag for granular control over SalesForce settings initialization
    - Updated `All` flag to include `SalesForce`
    - Enhanced XML documentation with comprehensive guide on:
      - How the Flags enum pattern works using powers of 2
      - Step-by-step instructions for adding new settings flags
      - Usage examples for combining and checking flags

- **Modernized Extension Methods with C# 14 Syntax and Enhanced Functionality:**
  - **Refactored `AuthenticationUtilityExtensions.cs` to use modern C# 10+ extension block syntax:**
    - Migrated to `extension(TType target)` pattern for cleaner, more maintainable code
    - **Renamed `ExtractValueFromResponse` to `Between`** for clarity and brevity
      - Added optional `throwOnError` parameter (defaults to `false`) for flexible error handling
      - Returns empty string and logs warnings by default instead of throwing exceptions
      - Provides detailed console diagnostics for debugging extraction failures
      - Enhanced XML documentation with usage examples
    - **Renamed `ExtractValueFromResponseHeader` to `GetValue`** and modernized implementation
      - Now extends `Dictionary<string, string>` directly
      - Simplified to use `TryGetValue` for cleaner, more efficient lookups
      - Returns empty string if key not found
    - **Renamed `GetCookiesFromHeader` to `FilterAndTruncateValues`** and made it generic
      - Now extends `List<KeyValuePair<string, IEnumerable<string>>>` for broader applicability
      - Added default parameters: `filterKey = "Set-Cookie"`, `truncateAt = "domain"`
      - Can be used for any header filtering and truncation scenarios, not just cookies
      - Improved variable names (`results` instead of `cookies`) for generic context

  - **Fixed SAML Token Extraction Issues:**
    - Corrected SAMLRequest extraction pattern from single quotes to double quotes to match actual HTML format
    - Corrected SAMLResponse extraction pattern: `name="SAMLResponse" value="(.*?)"` matching NeoLoad-style regex patterns
    - All extractions now properly handle HTML form input values with correct delimiters

- **Code Quality and Consistency Improvements:**
  - Standardized all `queryParams` dictionary formatting in `SalesForceToken.cs` to match `OAuthROPC.cs` style:
    - Consistent spacing after commas: `{ "key", "value" }`
    - Removed trailing commas from last entries
    - Improved readability and maintainability
  - All SalesForce-related code follows existing OAuth patterns and architectural conventions

- **Documentation and Developer Experience:**
  - Added comprehensive XML documentation for all new classes, methods, and properties
  - Included step-by-step authentication flow comments in `RunSalesForceLogin` method
  - Enhanced error messages with context-aware diagnostics for troubleshooting authentication failures

## 1.1.8

### Updates

- **Enhanced Output Log File Handling for Parallel Test Execution:**
  - **Fixed Critical File Locking Issues in BaseLog.DisposeBaseLog():**
    - Added intelligent retry logic with exponential backoff (100ms, 200ms, 300ms) using `Task.Delay` instead of `Thread.Sleep` for better thread pool efficiency
    - Implemented `WriteFileWithRetryAsync` helper method to handle transient `IOException` errors when multiple tests attempt to write log files simultaneously
    - Uses non-blocking async/await pattern to improve overall throughput when tests run in parallel
  - **Improved Log Filename Uniqueness:**
    - Changed filename format from `Output{timestamp}.txt` to `Output{timestamp}_{8-char-guid}.txt`
    - Uses femtosecond-precision UTC timestamp combined with 8-character GUID suffix to prevent filename collisions
    - Reduced GUID length from 32 to 8 characters to avoid long file path issues on agent VMs with deep directory structures
    - Example: `Output20260509185257766991_a1b2c3d4.txt`
  - **Added Configurable Output Logs Control:**
    - Introduced `ENABLE_OUTPUT_LOGS` boolean setting in `DomainSettings` (defaults to `true`)
    - Updated `BaseLog.DisposeBaseLog()` to check setting before writing log files
    - Provides clear console message when output logs are disabled for easier troubleshooting

- **Added ObservedCallsRecorder Feature with Configurable Toggle:**
  - Introduced `ENABLE_OBSERVED_CALLS_RECORDER` boolean setting in `DomainSettings` (defaults to `true`)
  - Enhanced `ServiceRequestExtensions.RunService()` to optionally record API call details to JSON files for test case coverage reporting
  - Records include request details, response status code, content, and timestamps
  - Wrapped recorder logic in try-catch to prevent non-critical logging errors from failing tests
  - Provides clear console messages when recorder is disabled or encounters errors

- **Improved Console Logging Context in ServiceRequestExtensions:**
  - Enhanced error and informational messages to include `finalUrl` for better observability
  - Makes it easier to identify which specific API endpoint triggered errors or had features disabled during test execution
  - Helps with debugging in parallel test scenarios where multiple URLs are being tested concurrently

- **New Configuration Parameters:**
  - `ENABLE_OUTPUT_LOGS` (boolean): Controls whether output log files are written to disk. Defaults to `true`.
  - `ENABLE_OBSERVED_CALLS_RECORDER` (boolean): Controls whether API call details are recorded for coverage reporting. Defaults to `true`.

- **These improvements address file locking conflicts and "file is being used by another process" errors** that occur during test cleanup when tests run in parallel, particularly on agent VMs and CI/CD pipelines.

## 1.1.7

### Updates

- **Added methods to generate an access token for WorkPartners applications:**
  - Added methods in ApplicationAuthentication.cs to call APIs.
  - Added unit tests.
  - Refactored existing authentication methods to utilize the new token generation methods for consistency and code reuse.
  - Removed dataconstants and made settings serialized.
  - Updated NuGet package references:
    - Microsoft.kiota.Abstractions.1.22.1

## 1.1.6 - N/A - Version was rolled back

## 1.1.5

### Updates

- **Added Direct Dependency for Security Vulnerability Mitigation:**
  - Added `Microsoft.AspNetCore.DataProtection` version 10.0.7 as a direct dependency to address a security vulnerability in version 10.0.0.
  - The vulnerable version 10.0.0 is currently consumed by another package that has not yet been updated.
  - This direct dependency ensures the secure version is used until upstream packages are updated.

## 1.1.4

### Updates

- **Enhanced Task handling with addition of new method:**
  - Added new async method WaitUntilConditionMet to TaskEx
  - Added applicable unit test for new method
  - Removed unused method

## 1.1.3

### Updates

- **Enhanced API Request and Response Logging:**
  - Added back `suppressLogging` parameter to `ServiceRequestExtensions` for granular control over request/response logging.
  - Enhanced response capture to include the JSON string sent in the request body via `sentJson = await response.RequestMessage.Content.ReadAsStringAsync()`.
  - Added new properties to `Response.cs`:
    - `SentJson`: Gets or sets the JSON string that was sent in the request body, if applicable.
    - `HttpResponseMessage`: Gets or sets the HttpResponseMessage associated with this response, which contains the HTTP response details such as status code, headers, and content.
  - Improved observability and debugging capabilities for API test automation.
- **Updated NuGet package references:**
  - Microsoft.AspNetCore.JsonPatch.10.0.7
  - Microsoft.AspNetCore.WebUtilities.10.0.7
  - Microsoft.Extensions.Caching.Memory.10.0.7
  - Microsoft.NET.Test.Sdk.18.5.0
  - System.Management.10.0.7
  - System.Security.Cryptography.Xml.10.0.7

## 1.1.2
- **Moved various extension methodsfrom Selenium project to Domain project** 
  - Updated namespaces and references accordingly
  - Resolved compilation errors in Selenium and API projects due to the move
  - **Updated NuGet package references:**
    - Microsoft.Graph.5.104.0
    - Microsoft.Identity.Web.4.8.0

## 1.1.1

### Updates

- **Enhanced API Result Handling for HTML Responses:**
  - Updated `Result<T>` class to properly handle HTML content type responses.
  - When response `Content-Type` is `text/html`, the `Data` property is set to `null` and raw HTML content is captured in the `Content` property.
  - Enables API tests to validate HTML responses (e.g., landing pages, error pages) by accessing the raw HTML string via `response.Result.Content`.
  - Added `Html_WithInvalidEndpoint_ReturnsHtmlResponse` test method to `StatusMethodTests.cs` to verify HTML response handling.
  - Improved flexibility for API testing scenarios that return non-JSON content types.
- **Updated NuGet package references:**
  - Microsoft.Data.SqlClient.Extensions.Azure.1.0.0

## 1.1.0
- **Incorporated the Automation-Tests-Logins solution into the new framework**- 
  - Added a 'core' project containing the Graph and OAuth code as well as Page Objects for B2C workflows
  - Added 2 new test projects for Logins API and Web smoke tests
  - Added mobile code from legacy framework to the SeleniumBase class to support mobile emulation/simulation in Selenium tests
  - Encrypted client secret and password in appsettings json files
  - Refactored SeleniumBase to incorporate latest mobile emulator/simulator code from legacy framework
  - Refurbished API Smoke tests to use API logging
  - Rev'd minor version to 1.1
  - Updated logging for Graph and OAuth smoke tests
  - Updated MemberSiteExtensions.cs to decrypt the encrypted client secret and password
  - Updted NuGet package references
  - Updated nuget-pr.yml to include test nodes for new projects

## 1.0.1

- **Added generic overload of WaitForCondition extension method:**
  public T WaitForCondition<T>(Func<IWebDriver, T?> condition,
    ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium,
    ApplicationTimeouts pollingInterval = ApplicationTimeouts.Short,
    string message = "the specified condition was not met before the expiration of the timeout!",
    bool failOnError = true)<T>(Func<IWebDriver, T?> condition,
    ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium,
    ApplicationTimeouts pollingInterval = ApplicationTimeouts.Short,
    string message = "the specified condition was not met before the expiration of the timeout!",
    bool failOnError = true)
  - **Appended NU1507 to NoWarn node in .csproj files to suppress warnings related to multiple package sources when using central package management.**    
  - **Updated NuGet package references:**
    - Microsoft.Playwright.1.59.0
    - Microsoft.Playwright.MSTest.v4.1.59.0
    - Selenium.Support.4.42.0
    - Selenium.WebDriver.4.42.0
- 
## 1.0.0

**We're excited to announce the 1.0.0 release of the Automation Base Shared Framework!** 
This milestone represents a stable, production ready foundation for Selenium, API, and Playwright testing projects across UPMC. 
The framework has been tested in multiple projects and is now ready for phase 2 adoption.

### Updates

- **Added Flexible Settings Configuration with Flags Enum:**
  - Introduced `ApiSettingsToApply` flags enum to provide granular control over which settings are applied during test initialization.
  - Enhanced `SetSharedSettings` method with optional `settings` parameter to selectively apply Azure DevOps, Reporting, LaunchDarkly, and Authentication settings.
  - Supports any combination of settings using bitwise operations for maximum flexibility:
    - Apply all settings (default behavior for backward compatibility)
    - Apply specific settings: `ApiSettingsToApply.Reporting | ApiSettingsToApply.Authentication`
    - Exclude specific settings: `ApiSettingsToApply.All & ~ApiSettingsToApply.LaunchDarkly`
  - Enables test projects to opt out of unnecessary settings initialization, improving test startup performance and reducing dependencies.
  - Maintains full backward compatibility - existing code continues to work without modifications.


## 0.3.6

### Updates

- **Enhanced Edge WebDriver Stability for Agent VM Environments:**
  - **Fixed Critical NullReferenceException in WebDriverFactory:**
    - Added defensive null checks for `DriverTypeInstance` and `DriverTypeInstance.WebDriver` before accessing properties
    - Improved error handling in `EdgeDriverTypeInstance.Create()` to properly validate task completion and throw meaningful exceptions when driver creation fails
    - Enhanced exception logging to include full exception details instead of just the message for better diagnostics
  - **Fixed Critical Port Conflict Issue:**
    - Changed from hardcoded `--remote-debugging-port=9222` to `--remote-debugging-port=0` (dynamic port allocation)
    - Prevents "Chrome instance exited" errors when multiple tests run concurrently or orphaned processes exist
    - Refactored CleanupOrphanedProcesses and added it to the start of the Create workflow
    - System automatically assigns available ports, eliminating port binding conflicts
  - **Fixed Profile Locking Issues:**
    - Changed from shared user profile path to unique temporary profile per test instance
    - Uses `%TEMP%\EdgeProfile_{GUID}` pattern to prevent profile locking conflicts
    - Enables safe concurrent test execution on the same VM
  - Added critical stability flags to prevent intermittent "session not created: Chrome instance exited" errors on pipeline agents and VM environments:
    - `--disable-dev-shm-usage`: Prevents shared memory issues in resource-constrained environments
    - `--disable-gpu`: Prevents GPU-related crashes, especially in headless mode
    - `--disable-software-rasterizer`: Prevents software rendering fallback issues
    - `--disable-extensions`: Reduces startup complexity and potential failure points
    - `--disable-background-networking`, `--disable-background-timer-throttling`, `--disable-backgrounding-occluded-windows`, `--disable-renderer-backgrounding`: Prevents background processes that can cause resource contention on agent VMs
  - Addressed several issues with screenshot capture workflow
  - Improved retry logic leveraging existing `TaskEx.WaitUntilTaskCompletes` infrastructure:
    - Automatically retries driver creation using configurable timeout and delay settings
    - Orphaned process cleanup between retries via `WebDriverExtensions.CleanupOrphanedDriverProcesses`
    - Properly disposes of failed services to prevent resource leaks
    - Enhanced logging for each retry attempt for better observability and troubleshooting
    - Fails fast for non-transient errors to maintain quick feedback
  - Refactored SeleniumSettings constructor to simplify evaluation of Properties dictonary
  - Updated NuGet package references
  - **These improvements address the root causes of intermittent browser startup failures and null reference exceptions** in CI/CD pipelines, particularly when multiple tests run concurrently or on resource-constrained agent VMs, regardless of the VM account used.

## 0.3.5

### Updates

- **Added additional rules to .editor.config
- **Added global Usings.cs file for several projects and migrated using directives as appropriate
- **Added TimeoutToTimeSpan extension from legacy framework
- **Addressed/implemented numerous suggestions from AI & ReSharper
- **Chained StringBuilder objects .AppendLine methods
- **Cleaned up ambiguous references by replacing ToDescription() with Description()
- **Cleaned up white-space
- **Deleted extraneous using directives
- **Implemented File-Scoped namespaces across entire solution
- **Refactored workflow logic in VerifyAutoTestUsersSegmentExistsOnFlagKey method
- **Removed extraneous references to ServiceStack in .csproj files
- **Removed references to obsolete method ServicePointManager
- **Updated GitVersion.yml
- **Updated unit tests to employ enhanced TestCategoryAttribute (TestCategory<T>) where applicable in all unit tests
- **Updated unit test assertions to use AwesomeAssertions methods where applicable 
- **Updated unit test attributes to ensure proper hierarchy
- **Updated NuGet package references
  - Azure.Identity.1.19.0
  - Microsoft.AspNetCore.JsonPatch.10.0.5
  - Microsoft.AspNetCore.WebUtilities.10.0.5
  - Microsoft.Data.SqlClient.7.0.0
  - Microsoft.Extensions.Caching.Memory.10.0.5
  - Microsoft.Identity.Web.4.6.0
  - System.Management.10.0.5

Note that there is a v.3.3.1 update for Upmc.LaunchDarkly.ApiObjects but applying hte update resulted in compilation errors dues to changes in params for some methods which will be investigated for the next PR.

## 0.3.4

### Updates

- **Enhanced TestCategoryAttribute with Generic Support for Custom Test Trait Enums:**
  - Added generic `TestCategoryAttribute<TEnum>` class to support consumers using their own custom test trait enums outside this solution.
  - The new generic attribute accepts any enum type through a type parameter (`TEnum`) constrained to `struct, Enum`.
  - Maintains full backward compatibility with the existing `TestCategoryAttribute` that uses the built-in `TestTrait` enum.
  - Enables external consumers to categorize tests using their own domain-specific test trait enumerations while leveraging the same attribute infrastructure.
  - Example usage: `[TestCategory<MyCustomTestTrait>(MyCustomTestTrait.Critical, MyCustomTestTrait.Nightly)]`

## 0.3.3

### Updates

- **Improved Browser Window Size Management and Navigation Testing:**
  - Added `--window-size=1920,1080` browser argument for pipeline agents to ensure consistent viewport dimensions during automated test execution.
  - Introduced new runsettings parameters for configurable window size management:
    - `SELENIUM_SET_WINDOW_SIZE` (boolean): Controls whether to set a custom window size.
    - `SELENIUM_WINDOW_SIZE` (string): Specifies the window dimensions (defaults to "1920,1080" if not provided).
  - Enhanced test case for verifying browser responsiveness and navigation element visibility.
  - Ensures proper testing of responsive navigation elements across different browser window sizes and environments.
- **Enhanced Process Management Error Handling for Pipeline Agents:**
  - Improved `GetBrowserProcessByName` method with fallback logic to handle scenarios where browser processes cannot be matched by start time or main window handle.
  - Added comprehensive exception handling to `GetChildProcesses` method to gracefully handle process enumeration failures on pipeline agents with restricted permissions.
  - Both methods now provide better resilience in automated testing environments and on-premises build agents.

## 0.3.2

### Updates

- **Removed Droid.Image NuGet Package:**
  - Removed the Droid.Image package due to security vulnerabilities and lack of maintenance (last updated in 2019).
  - Ensures the framework remains secure and compliant with modern dependency standards.

## 0.3.1

### Updates

- **Migrated All Extension Methods to C# 14 Extension Blocks:**
  - Refactored all extension methods across the codebase to use C# 14 extension blocks for improved clarity, maintainability, and modern syntax.
  - Extension blocks now group related extension members by target type, replacing static extension methods.

## 0.3.0

### Updates

- **Refactored `ServiceRequestExtensions` for Modern API Handling:**
  - Removed all RestSharp dependencies and logic in favor of a unified ServiceStack and `HttpClient` approach.
  - Introduced automatic detection and handling of `application/x-www-form-urlencoded` requests using `HttpClient` for OAuth and similar endpoints, ensuring correct content-type and body formatting.
  - All other requests now use ServiceStack's `JsonApiClient` for consistent JSON API automation.
  - Refactored and modularized the main execution logic:
    - Parameter processing, request construction, and sending are now handled by dedicated helper methods for clarity and maintainability.
    - The main `RunService<TResponse>` method is now smaller, easier to read, and focused on orchestration and response handling.
  - Improved support for both query string and request body parameters, including correct serialization and header management.
  - Enhanced extensibility for future API types and content handling.

- **Migration Note:**
  - The framework no longer uses RestSharp. All API automation is now handled through ServiceStack and native .NET HTTP clients, providing better flexibility, maintainability, and compatibility with modern .NET projects.

## 0.2.0

### Updates

- Refactored and expanded settings management across API, Playwright, Selenium, and Domain projects.
- Added new static properties and improved configuration loading in `DomainSettings.cs`.
- Updated `ApiSettings.cs`, `SeleniumSettings.cs`, and `AzureDevOpsSettings.cs` to support additional parameters and environment variables.
- Improved documentation and XML comments for all settings classes.
- Enhanced flexibility for test site and endpoint configuration via tokenized parameters.

### Example Usage
To consume the new settings changes, set up your base test file in each testing project (e.g., `ApiBaseTest.cs` in `Upmc.Automation.Api.Tests.Setup`) as follows:

```csharp
{
    [TestClass]
    public class ApiBaseTest : ApiBase
    {
        [AssemblyInitialize]
        public static void AssemblyInitialize(TestContext context)
        {
            SetRunsettings(context);
        }

        [TestInitialize]
        public void SetApiBaseUris()
        {
            // Set the base URIs for API testing using the updated ApiSettings class
        }
    }
}
```

Repeat similar setup in your Selenium, Playwright, or other test project base files, referencing the appropriate settings class for each project.

## 0.1.1

### Updates
- Synchronized codebase with CT and Apollo Frameworks for improved compatibility and shared functionality.
- Introduced new features including enhanced test execution, reporting, and error handling.
- Implemented Assembly, Class, and Method level attributes to enable advanced test categorization and filtering in test runs.
- Improved test structure and organization for easier maintenance and scalability.
- Updated documentation for new features and attribute usage.

## 0.1.0

### Updates
- Initial commit establishing the Automation Base Shared Framework.
- Provided core architecture for Selenium, API, and Domain testing projects.
- Implemented foundational test base classes and utilities for browser automation and API testing.
- Added basic configuration management and environment setup.
- Included initial set of reusable controls, views, and extension methods for test development.
- Established project structure and naming conventions for future expansion.