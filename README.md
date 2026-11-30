# AWAREX -- Backend API Documentation

**Project:** AWAREX University Course Search -- Reflected XSS CTF Lab\
**Backend Framework:** ASP.NET Core Web API (.NET 10)\
**API Type:** REST API\
**Data Storage:** In-memory

## 1. Server Information

**Base URLs (local development):** - HTTPS: `https://localhost:7159` -
HTTP: `http://localhost:5213`

> These URLs work on the development machine. A frontend running on
> another device cannot use `localhost` to reach this backend.

## 2. Available Endpoints

### 2.1 Course Search

-   **Endpoint:** `/courses/search`
-   **Method:** `GET`
-   **Query parameter:** `q` (string, optional)
-   **Response content type:** `text/html`

Example:

``` http
GET /courses/search?q=CS201
```

A successful response (`200 OK`) is an HTML page containing the AWAREX
heading and matching course rows (ID, code, name, and credit hours).

If the WAF detects a blocked pattern, the endpoint returns
`400 Bad Request` with:

``` text
Request blocked by WAF
```

### 2.2 Flag Submission

-   **Endpoint:** `/api/flag/submit`
-   **Method:** `POST`
-   **Request content type:** `application/json`

Request body:

``` json
{
  "flag": "AWAREX{REFLECTED_XSS_WAF_BYPASS}"
}
```

Correct flag response (`200 OK`):

``` json
{
  "success": true,
  "message": "Congratulations! You completed the challenge."
}
```

Incorrect flag response (`400 Bad Request`):

``` json
{
  "success": false,
  "message": "Incorrect flag. Try again."
}
```

Empty flag response (`400 Bad Request`):

``` json
{
  "success": false,
  "message": "Flag cannot be empty."
}
```

## 3. WAF Configuration

The current `SimpleWaf` blocks these tag names: - `script`, `img`,
`svg`, `iframe`, `a`, `input`, `video`, `object`

It blocks these event names: - `onerror`, `onload`, `onclick`,
`onmouseover`, `onfocus`

The following names are not in the blacklist: - `body` - `onresize`

Matching is case-insensitive. The current implementation uses regular
expressions and checks blocked event names anywhere in the supplied
input, not only within HTML attributes.

## 4. CORS Configuration

The current `FrontendPolicy` allows any origin, header, and method. This
is a permissive development setting. Before deployment, replace it with
the actual frontend origin.

## 5. Frontend Integration Notes

1.  Use the backend base URL as the API origin.
2.  Call `GET /courses/search?q=...` for course search.
3.  The course-search endpoint returns **HTML**, not JSON.
4.  Handle `400 Bad Request` as a WAF-block response when the response
    body contains `Request blocked by WAF`.
5.  Call `POST /api/flag/submit` with a JSON body containing the `flag`
    property.
6.  Display the returned success or error message.

## 6. Running the Backend

1.  Open `AWAREX-XSS-Lab.sln` in Visual Studio.
2.  Run the ASP.NET Core project.
3.  Confirm the actual listening URLs in the Visual Studio output or
    `Properties/launchSettings.json`.
4.  Share the reachable backend URL with the frontend developer.

**Important:** `localhost` refers to the current computer. If the
frontend runs on a different device, configure a network-accessible
backend address and ensure the relevant firewall/network settings permit
access.

## 7. Backend Components

  Component             Responsibility
  --------------------- ----------------------------------------------------
  `CoursesController`   Course search endpoint
  `FlagController`      Flag validation endpoint
  `SimpleWaf`           Input filtering
  `Course.cs`           Course data model
  `FlagRequest.cs`      Flag request model
  `Program.cs`          Application configuration and service registration

## 8. Implementation Status and Scope

The current backend includes course search, HTML reflection, the simple
blacklist WAF, and flag validation. This documentation describes the
implemented API behavior; it does **not** claim that the full
exploit-chain scenario described in the original challenge specification
has been implemented or end-to-end tested.

**Deployment warning:** The search endpoint intentionally reflects the
query into HTML without encoding. Keep this training application
isolated and do not expose it publicly.
