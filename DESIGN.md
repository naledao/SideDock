---
name: SideDock Marketing Surface
description: Editorial download surface for turning a Windows desk into a larger, more useful workspace.
colors:
  paper: "#f8f7e9"
  paper-deep: "#ece9dc"
  ink: "#141515"
  ink-soft: "#565653"
  muted: "#74736d"
  rule: "#c8c4b5"
  acid: "#bcf808"
  acid-deep: "#83ad00"
  white: "#fffef8"
typography:
  display:
    fontFamily: "Zalando Sans Expanded, Microsoft YaHei, sans-serif"
    fontSize: "clamp(3.25rem, 5.1vw, 5.9rem)"
    fontWeight: 600
    lineHeight: 0.91
    letterSpacing: "-0.055em"
  body:
    fontFamily: "DM Sans, Microsoft YaHei, sans-serif"
    fontSize: "16px"
    fontWeight: 400
    lineHeight: 1.55
  label:
    fontFamily: "DM Sans, Microsoft YaHei, sans-serif"
    fontSize: "11px"
    fontWeight: 500
    lineHeight: 1.2
    letterSpacing: "0.22em"
rounded:
  sm: "1.5px"
  circle: "50%"
spacing:
  xs: "8px"
  sm: "12px"
  md: "18px"
  lg: "28px"
  xl: "42px"
  section: "82px"
components:
  button-primary:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.white}"
    rounded: "{rounded.sm}"
    padding: "13px 15px"
    height: "72px"
  button-secondary:
    backgroundColor: "{colors.white}"
    textColor: "{colors.ink}"
    rounded: "{rounded.sm}"
    padding: "13px 15px"
    height: "72px"
  index-marker:
    backgroundColor: "{colors.acid}"
    textColor: "{colors.ink}"
    rounded: "{rounded.circle}"
    size: "33px"
---

# Design System: SideDock Marketing Surface

## Overview

**Creative North Star: "The Desktop Culture Spread"**

SideDock is presented as a warm-paper technical magazine for people who already think in desks, ports, screens, and routes. The surface puts the useful outcome first: a Windows laptop and Android tablet sharing one workspace. Near-black ink supplies authority, fluorescent chartreuse marks the next action, and thin rules keep the page feeling edited rather than templated.

The page is intentionally flat and typographic. Real SideDock screenshots carry the product proof, while the single workspace plate supplies a human working scene. The composition reads left to right as promise, evidence, and connection index. Every control remains factual and traceable to the README product constraints.

**Key Characteristics:**
- Warm paper field with near-black ink and one chartreuse action color.
- Oversized compressed editorial type paired with practical body text.
- Thin rules, compact indices, and numbered routes instead of generic feature cards.
- Full-color product screenshots used as evidence inside an otherwise restrained system.

## Colors

The palette is a warm editorial ground with one deliberately rare fluorescent signal color.

### Primary
- **Fluorescent Chartreuse** ({colors.acid}): Download actions, active tabs, route markers, and focus state.
- **Deep Chartreuse** ({colors.acid-deep}): Text-safe accent for small active labels and list markers.

### Neutral
- **Warm Paper** ({colors.paper}): Main page field and the background of readable sections.
- **Paper Deep** ({colors.paper-deep}): Quiet tonal shift for secondary surfaces.
- **Near-Black Ink** ({colors.ink}): Navigation rail, primary text, dark buttons, and proof section.
- **Soft Ink** ({colors.ink-soft}): Supporting copy and explanatory text.
- **Muted Graphite** ({colors.muted}): Eyebrows, captions, metadata, and inactive labels.
- **Rule Grey** ({colors.rule}): One-pixel structural dividers.
- **Editorial White** ({colors.white}): Button interiors and high-contrast image frames.

### Named Rules

**The One Signal Rule.** Chartreuse is reserved for actions, active states, and route points; it should remain scarce enough to feel like a signal.

## Typography

**Display Font:** Zalando Sans Expanded (with Microsoft YaHei and sans-serif fallbacks)
**Body Font:** DM Sans (with Microsoft YaHei and sans-serif fallbacks)
**Label/Mono Font:** DM Sans at tracked small sizes

**Character:** The display face is broad, compressed, and declarative; DM Sans keeps instructions and technical facts calm and legible. Chinese display copy uses the same tight line-height and negative tracking so the editorial voice survives localization.

### Hierarchy
- **Display** (600, `clamp(3.25rem, 5.1vw, 5.9rem)`, `0.91` line-height): Hero promise and major section titles.
- **Headline** (600, `clamp(2.4rem, 4.3vw, 4.9rem)`, `0.94` line-height): Dark proof section statements and section-level emphasis.
- **Title** (600, `19px`): Connection tabs, download labels, and feature names.
- **Body** (400, `16px`, `1.55` line-height): Explanations, facts, and limitations; keep measure near 52ch.
- **Label** (500, `11px`, `0.22em` tracking, uppercase where English is used): Navigation metadata, eyebrows, captions, and index kickers.

### Named Rules

**The Two Voice Rule.** Use the expanded display face for declarations and DM Sans for anything the visitor must operate or verify.

## Layout

The desktop surface uses a full-width black top rail followed by a paper spread with a three-column hero: copy and downloads on the left, a tall workspace plate in the center, and USB/LAN/MEDIA index entries on the right. The content container is capped at 1440px with a 4vw side inset. Sections use thin rules and an 8/12/18/28/42/82px spacing rhythm.

At 1100px the index drops below the hero into three columns. At 760px the rail becomes a compact menu, the hero and evidence layouts collapse to one column, and tab groups become stacked or two-up controls. All interactive controls preserve focus rings and keep the chartreuse signal visible in the compact layout.

## Elevation & Depth

This is a flat-by-default system. Depth comes from tonal layering, image framing, one-pixel rules, and a restrained ambient shadow under the screenshot gallery (`0 18px 45px rgba(20, 21, 21, .14)`). Avoid decorative bevels, gradients, and floating glass surfaces; the product screenshots and the dark proof block provide the dimensional contrast.

### Named Rules

**The Flat-by-Default Rule.** Surfaces stay flat at rest; the only lift is the small hover translation on download buttons and the practical shadow under evidence screenshots.

## Shapes

Corners are nearly square (`1.5px`) to keep the page closer to a printed spread than a rounded SaaS dashboard. The only recurring curved shape is the circular numbered route marker. Borders are one-pixel solid rules, and images are clipped by their frame rather than by decorative organic shapes.

## Components

### Buttons
- **Character:** Tactile download rails with editorial labels and a clear platform icon.
- **Shape:** Nearly square corners (`1.5px`) with a one-pixel ink border.
- **Primary:** Near-black background, editorial white text, 72px minimum height, and compact internal padding.
- **Hover / Focus:** Chartreuse fill, ink text, three-pixel chartreuse-deep focus outline, and a three-pixel upward translation.
- **Secondary:** Editorial white or warm paper fill with the same border and interaction treatment.

### Index Entries
- **Character:** Numbered route markers that make USB, LAN, and optional media read like a technical contents page.
- **Shape:** Full-width top rule, circular 33px marker, and a two-column marker/text grid.
- **State:** Chartreuse marker is always visible; connection diagrams expand the meaning below each entry.

### Cards / Containers
- **Corner Style:** Square or nearly square; no rounded cards.
- **Background:** Paper, paper-deep, or near-black depending on proof context.
- **Shadow Strategy:** Use only the evidence-gallery ambient shadow.
- **Border:** One-pixel rule grey for editorial separation.
- **Internal Padding:** 18px for index items, 30px for notes, 22px–30px for tab controls.

### Navigation
- **Style:** Black full-width rail with the SideDock mark, compact white links, and a chartreuse download cue.
- **States:** Links turn chartreuse on hover; the mobile menu keeps the same black surface and adds a subtle top rule.

### Evidence Gallery
The console gallery pairs a real SideDock Host screenshot with a factual caption and tab strip. Tabs use a three-pixel chartreuse underline when active; the image frame carries the only ambient shadow in the system.

## Do's and Don'ts

### Do:
- **Do** keep the warm paper, near-black ink, and chartreuse signal consistent across new sections.
- **Do** use real SideDock UI screenshots for proof and label synthetic scene imagery as illustrative where appropriate.
- **Do** keep platform actions explicit: Windows desktop and Android client remain separate downloads.
- **Do** preserve the left-to-right promise/evidence/index reading order on desktop.
- **Do** keep all controls keyboard-focusable with the chartreuse-deep outline.

### Don't:
- **Don't** add gradients, glassmorphism, oversized rounded cards, or generic SaaS feature grids.
- **Don't** use the expanded display face for dense explanatory copy.
- **Don't** turn numbers into performance claims; they are route labels or requirements.
- **Don't** invent testimonials, customer logos, pricing, benchmarks, or stability promises.
- **Don't** bury the prototype status or the USB/LAN prerequisites.
