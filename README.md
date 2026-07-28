# SharpReports

> **Build once in HTML. Export anywhere.**

SharpReports is a lightweight, dependency-free reporting engine for .NET that converts report-oriented HTML into professional documents such as **PDF, Excel, Word, images, and other printable formats**.

Unlike browser-based solutions, SharpReports is designed specifically for **business reporting**. It focuses on deterministic layouts, fast rendering, and minimal deployment requirements without relying on Chromium, Playwright, Puppeteer, Java, or external executables.

---

## Why SharpReports?

Many existing HTML-to-PDF solutions require embedding a browser engine or shipping large external runtimes.

SharpReports takes a different approach.

- ✅ Pure .NET implementation
- ✅ No Chromium
- ✅ No Playwright or Puppeteer
- ✅ No Java
- ✅ No external executables
- ✅ Lightweight deployment
- ✅ Optimized for business reports
- ✅ Server-side friendly
- ✅ Cross-platform (.NET Standard)

---

## Designed For

SharpReports is intended for generating business documents such as:

- Invoices
- Payment Receipts
- Fee Receipts
- Purchase Orders
- Quotations
- Delivery Challans
- Salary Slips
- Certificates
- ID Cards
- Shipping Labels
- Barcode & QR Labels
- Statements
- Reports
- Email Attachments

Ideal for:

- ASP.NET Core APIs
- Background Services
- Hangfire Jobs
- Quartz Jobs
- Windows Services
- Console Applications
- WinForms
- WPF
- Cloud Applications
- Docker Containers

---

# Features

## HTML Support

Supports report-oriented HTML including:

- html
- head
- body
- div
- span
- p
- br
- hr
- h1 - h6
- table
- thead
- tbody
- tfoot
- tr
- td
- th
- img
- ul
- ol
- li
- strong
- b
- em
- i
- u
- a

---

## CSS Support

Supports common report styling:

- Fonts
- Colors
- Background colors
- Borders
- Padding
- Margins
- Width & Height
- Text Alignment
- Vertical Alignment
- Line Height
- White Space
- Word Wrap
- Page Breaks

---

## Image Sources

Supports images from:

- Local files
- Relative paths
- Remote URLs
- Base64 encoded images

---

## Export Formats

Planned export formats:

- PDF
- Excel (.xlsx)
- Word (.docx)
- OpenDocument (.odt)
- OpenSpreadsheet (.ods)
- PNG
- JPEG
- BMP
- TIFF
- Plain Text

---

# Philosophy

SharpReports is **not** a web browser.

It is a **document rendering engine** built specifically for business reports.

The goal is to render report-oriented HTML consistently across multiple output formats using a single rendering pipeline.

```
HTML
    │
    ▼
HTML Parser
    │
    ▼
CSS Resolver
    │
    ▼
Layout Engine
    │
    ▼
Pagination
    │
    ▼
Render Document
    │
    ▼
Exporter
```

---

# Example

```csharp
string html = File.ReadAllText("Invoice.html");

byte[] pdf = await SharpReports
    .FromHtml(html)
    .ExportAsync(ExportFormat.Pdf);

File.WriteAllBytes("Invoice.pdf", pdf);
```

---

# Project Goals

- Simple API
- High performance
- Deterministic rendering
- Small deployment footprint
- Cross-platform support
- Business-report focused
- Zero external runtime dependencies

---

# Project Status

🚧 Early development

SharpReports is currently under active development.

The first milestone focuses on:

- HTML Parser
- CSS Resolver
- Layout Engine
- PDF Export
- Excel Export

Additional exporters and features will be added incrementally.

---

# Contributing

Contributions, ideas, feature requests, and bug reports are welcome.

If you'd like to contribute, feel free to open an issue or submit a pull request.

---

# License

This project will be released under the MIT License.
