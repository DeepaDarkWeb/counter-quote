# Answers

- **Name:** Deepa Kunder
- **Email:** [Enter the email address used for the application]
- **Phone:** [Optional]

## 1. What did you need to research, and how did you do it?

I researched how countertop fabrication businesses calculate quotations and which factors influence the final price.

I focused on:
- Material pricing based on countertop area.
- Fabrication and installation charges.
- Edge profiles and their pricing, generally based on linear feet.
- Additional charges for sink cutouts and custom corner treatments.
- Measurements required for rectangular and multi-section countertop layouts.

I referred to the following resources:

1. [Countertop pricing methods – Stonify](https://www.stonify.io/resources/industry-knowledge/pricing-methods)
2. [How to price countertop add-ons – Stonify](https://www.stonify.io/resources/industry-knowledge/pricing-add-ons)
3. [Caesarstone Fabrication and Installation Guide](https://architype.eu/media/presentations/Caesarstone/%D0%9A%D0%B0%D1%82%D0%B0%D0%BB%D0%BE%D0%B3/Caesarstone.%20Fabrication%20and%20installation.pdf)

These resources helped me understand the different pricing components and the importance of accurate measurements.

The exact prices implemented in my application are illustrative values for demonstrating the quotation logic. They have not been validated against actual local fabricator quotations.

## 2. How did you decide what to charge for, and how?

I designed the pricing calculator using separate cost components so that customers can understand how their quotation is calculated.

The implemented pricing assumptions are:

| Component | Pricing |
|---|---:|
| Granite | $50 per sq. ft. |
| Quartz | $65 per sq. ft. |
| Marble | $75 per sq. ft. |
| Fabrication | $15 per sq. ft. |
| Installation | $10 per sq. ft. |
| Sink cutout | $150 per cutout |
| Eased edge | $8 per linear ft. |
| Bullnose edge | $12 per linear ft. |
| Ogee edge | $18 per linear ft. |
| Standard corner | $0 per corner |
| Rounded corner | $15 per corner |
| Beveled corner | $10 per corner |

The total quotation is calculated as:

**Total = Material + Fabrication + Edge + Corner + Sink Cutouts + Installation**

I chose this approach because it makes the pricing calculation easy to understand, maintain and extend.

The rates are configurable assumptions rather than market-verified prices. A production implementation should allow individual businesses to configure their own rates, currency and pricing rules.

## 3. How did you use AI? Where did it help, and how did you lead it?

I used ChatGPT as an AI development assistant throughout the assignment.

It helped me:
- Understand the assignment requirements and break the work into smaller tasks.
- Explore approaches for calculating rectangle, L-shaped and U-shaped countertop areas.
- Implement and refine the C# quotation calculation logic.
- Connect the React frontend with the ASP.NET Core backend.
- Understand Entity Framework migrations and database persistence.
- Investigate TypeScript build errors and backend API errors.
- Review implementation decisions and identify missing functionality.

I did not rely on AI-generated code without checking it. I reviewed the suggestions, integrated the changes into the project, ran the application, tested different countertop configurations and checked the API responses.

I also used automated tests and manual browser testing to verify the results.

AI helped accelerate implementation and debugging, while I remained responsible for the design choices, integration and verification.

## 4. What would you ask an industry expert to check or improve this?

I would ask a countertop fabricator to review the following:

1. Whether the material, fabrication and installation pricing assumptions are realistic.
2. Whether edge profiles should be charged per linear foot and how exposed edges should be calculated.
3. Whether sink cutouts should have different prices depending on sink type.
4. Whether corner treatments and corner counts are represented correctly for different countertop shapes.
5. Whether the geometry calculations reflect real fabrication measurements and material wastage.
6. Whether additional charges should be included for seams, backsplashes, overhangs, slab selection, delivery and installation complexity.

I would particularly like an experienced fabricator to validate the pricing model against actual shop quotations and identify any missing cost components.

## 5. What did you leave out, and what would you work on next?

To keep the implementation focused, I prioritised the main countertop drawing and quotation workflow.

The current implementation supports:
- Rectangle, L-shaped and U-shaped countertops.
- Dimension-based area calculations.
- Material, edge, corner, sink and installation options.
- Itemised quotation calculations.
- Saving and retrieving complete job details.
- Displaying saved countertop drawings and quotation breakdowns.

Features I would work on next include:

- Freehand drawing and more complex countertop shapes.
- Angled sections and bumpouts.
- More detailed sink and cooktop cutout positioning.
- Material slab utilisation and wastage calculations.
- Seam placement and backsplash pricing.
- Configurable pricing for individual businesses.
- More comprehensive frontend and backend validation.
- Additional automated tests for geometry and saved job scenarios.
- Better responsive layouts and quotation export options.

The current geometry calculations use simplified rectangular sections. They are intended for preliminary quotation estimates, not as final fabrication templates.

## How to run it

### Prerequisites

- .NET 8 SDK or compatible later SDK.
- Node.js and npm.
- Windows, macOS or Linux.
- A terminal or command prompt.

### 1. Restore and run the backend

From the project root:

```bash
cd backend
dotnet restore
dotnet tool restore
dotnet run --project ./CounterQuote.Api/CounterQuote.Api.csproj --urls http://localhost:5080
```

The backend API runs at:

`http://localhost:5080`

Swagger documentation:

`http://localhost:5080/swagger`

### 2. Run the frontend

Open another terminal:

```bash
cd frontend
npm install
npm run dev
```

Open:

`http://localhost:5173`

### 3. Run backend tests

From the backend directory:

```bash
dotnet test ./CounterQuote.sln
```

### 4. Create a production frontend build

From the frontend directory:

```bash
npm run build
```

The SQLite database is stored in the backend data directory. Database migrations are applied through the application's configured Entity Framework setup.

## What we should know to evaluate it

Suggested evaluation workflow:

1. Create a new job and enter a customer name.
2. Select Rectangle and enter dimensions.
3. Change the shape to L-Shape and test its dimensions.
4. Change the shape to U-Shape and test its dimensions.
5. Experiment with Granite, Quartz and Marble.
6. Change edge profiles and corner treatments.
7. Add sink cutouts and toggle installation.
8. Calculate a quotation and review its itemised breakdown.
9. Save the job.
10. Open the saved job and verify that its drawing, dimensions and quotation are displayed.

### Testing completed

- Backend automated tests: 31 passed, 0 failed.
- Frontend TypeScript compilation: successful.
- Vite production build: successful.
- Manual testing: Rectangle, L-shaped and U-shaped countertop calculations.
- Database testing: complete job and quotation data successfully saved and retrieved.

### Known limitations

- Pricing values are illustrative and require validation by actual countertop fabricators.
- Geometry calculations use simplified rectangular sections.
- Advanced shapes, freehand drawing, slab wastage and seam optimisation are not implemented.
- Older jobs created before the additional fields were introduced do not contain saved countertop configurations.
- The current implementation is intended for preliminary quotation estimates, not manufacturing-ready measurements.

## Screenshots

Add the following screenshots to the project in a folder named `screenshots/`.

1. `rectangle-quotation.png` – Rectangle drawing and quotation breakdown.
2. `l-shape-quotation.png` – L-shaped drawing and quotation breakdown.
3. `u-shape-quotation.png` – U-shaped drawing and quotation breakdown.

You can also include an additional screenshot of the saved job details page showing the drawing and complete quotation.
