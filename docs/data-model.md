# LizardWizard data model (Phase 1)

Design as of 2026-12-01. Nothing here is implemented yet.

All suggestions made during planning have been reviewed. Unsettled points are in section 12.

## 1. Scope

In scope:

- Several reptile profiles. Species: leopard gecko and bearded dragon.
- Profile notes.
- Logs: feeding (with supplements), weight, poop.
- Schedules for feeding, supplements and weighing.
- Calendar views: day, week and month. Weeks always start on Monday (decided 2026-12-10); the
  month view is a fixed grid of 6 weeks, padded with days from the months before and after.

One reptile per enclosure. There is no enclosure entity.

## 2. Overview

```
Reptile
 ├── ReptileNote
 ├── TrackingSetting
 ├── FeedingEntry ── FoodLine ──────── FoodItem
 │                └─ SupplementLine ── Supplement
 ├── WeightEntry
 ├── PoopEntry
 └── Schedule ──┬── ScheduleCompletion
                └── preset lines       (feeding schedules, optional)
```

Logs record what happened. Schedules describe what should happen.
**There is no stored link between a log entry and a scheduled item.**

Every record has `Id` (GUID), `CreatedAtUtc`, `UpdatedAtUtc` and `IsDeleted`.

## 3. Reptile

| Field | Required | Values |
|---|---|---|
| Name | yes | text |
| Species | yes | Leopard gecko, Bearded dragon |
| Sex | yes | Unknown (default), Male, Female |
| BirthDate | no | date |
| BirthDatePrecision | with BirthDate | Exact, Month, Year |
| LifeStage | no | Baby, Juvenile, Adult |
| LifeStageSetOn | with LifeStage | date |
| Status | yes | Alive (default), Deceased, Rehomed |
| StatusChangedOn | no | date |
| Image | no | file name |
| Morph | no | text |
| AcquiredDate | no | date |
| IsFavourite | yes | false (default), true |

Rules:

- A profile can hold a birth date, a life stage, or neither.
- Birth date precision says how the date was entered:
  - Exact: the actual birth date.
  - Month: an age in months ("about 4 months old"). Stored as today minus that many months, on the 1st.
  - Year: an age in years ("about 3 years old"). Stored as today minus that many years, on 1 January.
- A birth date shows the age, and the life stage is calculated from it using the limits below.
  The limits are rough placeholders, **not yet checked against a care guide**:

  | Species | Baby | Juvenile | Adult |
  |---|---|---|---|
  | Leopard gecko | under 4 months | 4 months to under 12 months | 12 months and over |
  | Bearded dragon | under 4 months | 4 months to under 18 months | 18 months and over |

- A manually chosen life stage should occasionally be confirmed by the user.
- Weight is not stored on the profile. A weight entered during setup becomes the first `WeightEntry`.
- Deceased and rehomed reptiles leave the main list and get no notifications. History stays viewable, and scheduled dates after the status change are not counted as missed.
- Favourites are listed first, then the rest, each in alphabetical order (decided 2026-12-16).
- Deleting is for mistakes and hides the profile and everything attached. Status is for real life changes.
- Dates cannot be in the future.

### ReptileNote

| Field | Required |
|---|---|
| ReptileId | yes |
| Title | no |
| Body | yes |

Notes are ordered by their timestamps. They have no tags.
The title is at most 50 characters and the body at most 2000.

### TrackingSetting

At most one per reptile per module: `ReptileId`, `Module`, `IsEnabled`.

- Modules: Feeding, Supplements, Weight, Poop.
- No row means disabled. A row is created the first time a module is turned on; after that
  `IsEnabled` is switched. `IsDeleted` is never used for this. Modules added in later versions start
  disabled, with no migration needed.
- Turning a module off hides it and sets an end date on its schedules. Data is kept.
- Turning it on again starts new copies of those schedules from that day, so dates from the time it was
  off are never missed.
- Supplements depends on Feeding, because supplements are logged in feeding entries. Supplements cannot be
  enabled while Feeding is disabled, so turning Feeding off also turns Supplements off.

## 4. Catalogs

Built-in rows use fixed GUIDs defined in code, so a future sync does not create duplicates.
Catalog items are archived, not changed or removed, so history stays correct.

### Supplement

Fields: `Name`, `HasCalcium`, `HasD3`, `HasMultivitamin`, `IsBuiltIn`, `IsArchived`.

| Built-in | Calcium | D3 | Multivitamin |
|---|---|---|---|
| Calcium without D3 | yes | | |
| Calcium with D3 | yes | yes | |
| Multivitamin | | | yes |
| Multivitamin with D3 | | yes | yes |

User-defined supplements come later and use the same structure.

### FoodItem

Fields: `Name`, `Unit` (Count, Portion), `IsBuiltIn`, `IsArchived`.

| Built-in | Unit |
|---|---|
| Cricket, Dubia roach, Mealworm, Superworm, Waxworm | Count |
| Leafy greens, Vegetables, Fruit | Portion |

This is a starter list. Every reptile sees all of it until food profiles are designed.

## 5. Logs

A note on any log entry is at most 2000 characters.

### FeedingEntry

| Field | Required | Notes |
|---|---|---|
| ReptileId | yes | one entry is for one reptile |
| Date | yes | local date |
| Outcome | yes | Fed, Refused |
| Note | no | |

**FoodLine:** `FeedingEntryId`, `FoodItemId`, `Quantity` (optional integer).

**SupplementLine:** `FeedingEntryId`, `SupplementId`, `FoodLineId` (optional: the food it was on),
`Amount` (optional).

Rules:

- A Fed entry has at least one food or supplement line. A supplement can be logged on its own.
- A Refused entry has no lines. The note can say what was offered.
- A partial feeding is Fed, with the quantity actually eaten.
- Choosing Refused greys out the lines; they are discarded only on save.

Entry popup, two modes saving the same structure:

- **Simple:** which food items and which supplements.
- **Detailed:** also quantities, and which supplement went with which food or on its own.

Switching modes keeps all data. In simple mode supplements are not tied to a food.
Detailed mode allows the same food on several lines. The last used mode is remembered.

### WeightEntry

Fields: `ReptileId`, `Date`, `Weight` (integer milligrams), `EnteredUnit`, `Note` (optional).

- The current weight is the newest entry by date. The history drives the progression chart.
- Weight is always stored in milligrams. The user picks a unit for entry, and values are converted.
- Every weight display has a unit dropdown. It defaults to the unit of the reptile's most recently entered weight.
- Units offered: mg, g, kg, oz, lb.
- A weight is more than 0 and at most 2000 kg, so it always fits in a 32-bit integer.
  On entry, anything above 2000 kg is stored as 2000 kg, and a negative weight becomes 0, which is not valid.

### PoopEntry

Fields: `ReptileId`, `Date`, `Note` (optional), `Image` (optional, one per entry).

Poop cannot be scheduled.

## 6. Schedules

### Schedule

| Field | Notes |
|---|---|
| ReptileId | |
| Type | Feeding, Supplement, Weighing |
| SupplementId | supplement schedules only |
| Repeat | see below |
| StartDate | |
| TimeOfDay | optional notification time; 06:00 when empty |
| EndDate | optional |
| Preset | optional, feeding only |

Schedules are optional.

| Repeat | Settings |
|---|---|
| Once | a date |
| Every X days | interval, counted from the start date |
| Weekly | one weekday |
| Every X months | interval, day of month 1 to 28 |

- Dates are fixed. Completing late does not move later dates.
- The first date is the first match on or after the start date.
- Several weekdays means several weekly schedules. Yearly is every 12 months.
- Schedules cannot be paused. For a break, set an end date and add a new schedule later.
- Editing the repeat rule keeps history: the old schedule ends on the date of the change and a new one
  takes over. Only dates after the change follow the new rule. Recorded completions are kept.

### Preset

What a feeding should contain: foods, quantities and attached supplements.
It is shown with the scheduled feeding and prefills the entry popup.
Logging copies the values, so editing a preset does not change past entries.

### ScheduleCompletion

Fields: `ScheduleId`, `DueDate`, `Result`, `Note` (optional).
At most one per schedule and due date.

| Schedule type | Results |
|---|---|
| Feeding | Fed, Refused, Skipped |
| Weighing | Completed, Skipped |
| Supplement | Completed, Skipped |

One stored enum, Completed, Refused, Skipped, where feeding shows Completed as "Fed".

Skipped exists only here, never on a log entry.

### Item states

Due dates are calculated from the repeat rule and are not stored. Only completions are stored.

| State | Meaning |
|---|---|
| Upcoming | future date, no completion |
| Due | today, no completion |
| Missed | past date, no completion |
| Fed / Completed, Refused, Skipped | has a completion |

Each schedule has its own items, even when two fall on the same date.

## 7. How logs and schedules interact

### Starting from a log entry

1. The user saves an entry.
2. If an open item of the same type (for supplements, the same supplement) is inside its matching
   window (see below), the app asks how to complete it, or to leave it open.
   - Feeding: Fed, Refused, Skipped, Leave open.
   - Supplement: Completed, Skipped, Leave open.
   - Weighing: Completed, Leave open.
3. A completed item sends no notification.

If several items qualify, the closest is offered first; on a tie, the future one.
The user can pick another. Without a qualifying item, nothing happens.

**Matching window:** the number of days between the entry date and the due date, either side, is at most
the smaller of 3 and one less than the schedule's interval in days.

| Schedule | Window |
|---|---|
| Daily | same day only |
| Every 2 days | 1 day |
| Every 3 days | 2 days |
| Every 4 days or longer, weekly, monthly, once | 3 days |

### Starting from a scheduled item

1. The user completes it, on time, early or later. A log entry is not required.
2. Feeding, Fed or Refused: the app asks whether to add a log entry, prefilled from the preset.
3. Weighing, Completed: the weight popup opens. Closing it leaves the item completed.
4. Skipped: no prompt.

### Rules

- An entry created from a scheduled item must not trigger the completion question again.
- Deleting a log entry does not reopen an item; it stays completed.
- An "Undo completion" action reopens an item.
- One popup covers a feeding and its supplements together.
- A supplement-only entry does not ask about feeding schedules.
- "Calcium every feeding" is handled by putting it in the preset.

## 8. Storage

- SQLite through sqlite-net-pcl, in the App project only.
- Shared holds plain domain models. App has separate storage classes and maps between them.
- Repositories sit behind interfaces in Shared.
- sqlite-net-pcl cannot store `DateOnly` (tested 2026-12-16, it throws). Dates are `yyyy-MM-dd` text.
- Timestamps are stored as .NET ticks. They are read back without their UTC marking, so the mapping has to
  mark them as UTC again.
- The database file is `lizardwizard.db3` in the app's private data folder.
- Sorting by name is done in C#, because SQLite's built-in sorting only handles English letters properly.
- Enums have explicit, never reused values.
- A schema version number from the first release, for migrations.
- Images are resized, copied into app storage and saved by file name.
- Phase 2: the server gets its own database and syncs through the REST API.

### Reptile table (approved 2026-12-16)

| Column | Stored as | Empty allowed |
|---|---|---|
| Id | text (GUID), primary key | no |
| Name | text | no |
| Species, Status, Sex | integer (enum value) | no |
| IsFavourite | integer (0 or 1) | no |
| BirthDate, LifeStageSetOn, StatusChangedOn, AcquiredDate | text, `yyyy-MM-dd` | yes |
| BirthDatePrecision, LifeStage | integer (enum value) | yes |
| Morph, ImageFileName | text | yes |
| CreatedAtUtc, UpdatedAtUtc | integer (ticks, UTC) | no |
| IsDeleted | integer (0 or 1) | no |

- Saving adds or updates the row and sets `UpdatedAtUtc`. Deleting only sets `IsDeleted`.
- Loading all reptiles returns every one that is not deleted, whatever its status.

## 9. Tests to add with the Shared code

- Due date calculation for each repeat type, including intervals and start date edges.
- Item states, including end dates, status changes and modules switched off and on.
- Which item is offered after a log entry: window size per interval, ties and daily schedules.
- Feeding entry validation (Fed needs a line, Refused has none).
- Age display for each precision, life stage limits, and weight unit conversion.
- Storage mapping: save and reload every entity.

## 10. Build order

1. Reptile profiles and notes.
2. Catalogs and feeding entries.
3. Weight and poop.
4. Calendar views (day, week, month) showing log entries.
5. Schedules and completions, added to the calendar.
6. Notifications. Test early on Android: permission, exact alarm limits, restore after reboot.

## 11. Deferred

- Food profiles per species (for example food weighed in grams, or prey fed by the piece).
- Pathologies.
- Shedding, ovulation, reproduction and brumation.
- Tagged notes and custom reminders. Tag ideas: Misc, Vet visit, Medication, Food event,
  Health, Enclosure maintenance.
- Custom supplements.
- Export and import of database and images.
- Server, sync and AI assistant.

Left out: day-night cycle and temperature tracking, shared enclosures.

## 12. Open questions

None at the moment. Still to do: check the life stage limits in section 3 against a care guide.
