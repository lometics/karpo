# Languages: the audit's entries (pending their numbers in docs\widgets.md)

The languages lane of the polish audit (2026-12-23): Karpo read in each of its 40 languages (English
and 39 translations, `Karpo.Core\Strings\*.json`, 3,235 keys each after this). Each entry says what was
wrong, what changed and how it is tested. The code cites them as `§NEW-L1` … `§NEW-L6`.

## §NEW-L1 The steps of a failed sign-in are said in the person's language (2026-12-23)

**What was wrong.** A CalDAV/CardDAV or an IMAP sign-in that finds no server says what it tried:
"Für example.com hat kein CalDAV- oder CardDAV-Server geantwortet. Versucht: …". The sentence was
translated; what stood in `{tried}` was not. `DavDiscovery` and `MailDiscovery` named their steps with
English constants (`"the domain's .well-known address"`, `"what the domain announces (SRV)"`,
`"the server you typed"`, `"the usual server names"`, `"what you typed"`) and wrote two outcomes in
English (`"no calendars or address books there"`, `"refused the password"`) straight into the list.
They are lowercase, so the ratchet (`HardCodedEnglishTests`: a capital and a space) never saw them.

**What changed.** Six keys beside `core.accounts.noMailServer`, in all 40 files:
`core.accounts.tried.wellKnown`, `.announced`, `.typed`, `.usual`, `.nothingThere`
("{step} ({host}): no calendars or address books there") and `.refusedPassword`
("{host}: refused the password"). The constants stay what a candidate is told apart by (the tests
and `MailCandidate.Step` compare them); `DavDiscovery.Said` and `MailDiscovery.Said` give a step's
words where the list is written. "autoconfig" and "SRV" are names and stay. What a server or .NET
itself says (`refused.Message`, `error.Message`) is still theirs: text Karpo is given, not Karpo's.

**Tested.** `TriedWordsTests` (German: each step differs from its constant and reads as the file has
it; a protocol's name and an unknown step stay as they are). `UntranslatedTests` holds the six keys
translated in every language; `StringFileTests` their places.

## §NEW-L2 Days, months, times and decimal signs come from the region, not from .NET's invariant culture (2026-12-23)

**What was wrong.** The dock runs with `InvariantGlobalization`, so `CultureInfo.CurrentCulture` is
the invariant culture for everybody: Sunday first, "Monday", "Dec", "14:05", a decimal point. `Nls`
and `RegionFormats` exist because of that, and these places went round them:

| Where | What a person saw | Now |
|---|---|---|
| An alarm's "Repeat on" rows (`OptionRows.Lines.cs`) | "Sunday … Saturday" in English, the week from Sunday, in every language and region; the dock never filled `OptionDevices.FirstDay` | the region's day names (`RegionFormats.DayName`), from the day Karpo's weeks start on (`Nls.FirstDayOfWeek`, set in `Dock.MenuSources`; the region's own where nobody says) |
| The same rows' summary, "Mon, Wed" (`OptionMenu.GroupValue`) | English abbreviations | `Nls.ShortDayName`, as the alarm's own line says them |
| A markets chart's month under its axis (`MarketReading`) | "Dec" | `Nls.ShortMonthName` (new: `LOCALE_SABBREVMONTHNAME1`, the calendar's where it is not Gregorian) |
| A calendar line with no event, its day (`CalendarIsland`) | the picture "dddd, d MMMM" for every region ("Wednesday, 23 December" in the US) | `Nls.LongDateWithoutYear` |
| An account's "Synced at …", "Synced 10 October at …", "events from October 2026 to …" (`AccountSyncRows`) | invariant "14:05" and English months | `RegionFormats.ShortTime`, `MonthDay`, `YearMonth` (new) |
| An import's "Exported from PC on …" (`TransferSummary`) | invariant "10/11/2026 14:05" | `RegionFormats.ShortDateAndTime` |
| Windows search's file sizes, "1.5 KB" (`WinSearchRank.SizeText`) | a point in every region | the region's decimal sign (`NumberMarks.Region`) |
| The top processes' "12.3%" (`ProcessTop.Percent`, and its measured room) | a point in every region | the region's decimal sign (`Nls.DecimalSeparator`) |

**Limits, on purpose.** The three in Core and the accounts (`AccountSyncRows`, `TransferSummary`,
`WinSearchRank`) follow the region as Windows has it; a time format chosen in Karpo's own Formats
menu is read in the dock only (`Nls`, "the only place an override is read") and does not reach them.
Day and month names are the region's, not Karpo's language's, as every date of Karpo's is (§36).

**Tested.** `RegionWordsTests` (a day named in de-DE, fr-FR, en-US; an alarm's seven rows in the
region's names from the day given and from the region's own; a month's short name in de-DE; the
region's time without seconds, day without year, month with it). `MenuValuesTests.AGroupSaysWhatItComesTo`
(the summary in de-DE: "Mo, Mi"). `ProcessTopTests.TheTenthIsSetOffByTheRegionsDecimalSign`,
`WinSearchRankTests.ASizeReadsAsFileExplorerSaysIt` ("1,5 KB"). `AccountSyncRowsTests` now expects the
region's forms.

## §NEW-L3 No static keeps a word of S (2026-12-23)

**What was wrong.** "Never cache a text" (§36): Karpo changes its language while it runs. The
layouts line kept its Status's "Add" in a `static readonly` array (`LayoutsLine.Add`), read once in
the language Karpo started in; after the person chose another, the one button of that line stayed in
the old one until Karpo was restarted.

**What changed.** `LayoutsLine.Add` is a property that reads `S.SettingsCommonAdd` when asked. Every
other word kept in a field is an instance's of something the dock rebuilds at a language change (a
tile, a page, a flyout: `Dock.Apply` closes the flyout and arranges the bars), or is keyed by
`Strings.Language` (`CellIsland.Measured`, `SystemStatus`, `HolidayCalendar`).

**Tested.** `CachedWordsTests.NoStaticKeepsAWordOfS` reads the C# of Karpo.Core, Karpo.Dock and
Karpo.Accounts (Roslyn) and fails on a static field or a static property's initialiser that reads
`S.Something` outside a lambda; `TheCheckTellsAKeptWordFromOneReadWhenAsked` holds the check itself.

## §NEW-L4 A singular that does not say its count is for exactly one; Arabic's and Romanian's counts read at every count (2026-12-23)

**What was wrong.** A pair's `.one` is picked by the language's rule (`Languages.IsOne`): one in most,
nought and one in French, Hindi and others, every count ending in one but eleven in Russian and
Ukrainian. That is right for "{count} уведомление" (21 уведомление) and wrong for a `.one` that does
not say its count: `dock.processes.endContent.one`, "Its process ends at once…", was said in Ukrainian
for an app with 21 or 31 processes ("Його процес завершиться…") and in French for none.

Arabic and Romanian have forms Karpo has no keys for (§36: they take `.other`, which a translator
words to read at every count). Six texts did not: they put a singular noun after the count.

**What changed.** The generator (`StringsGenerator.Emit`) picks a `.one` that has no `{count}` place
only for exactly one: `Strings.IsOne(count) && count == 1`. A `.one` that says its count keeps the
language's rule. And the texts, reworded with the count set apart or the unit abbreviated, as their
files already do elsewhere:

| Key | Was | Now |
|---|---|---|
| ar `dock.sports.tip.finishedDaysAgo.other` (2 to 30) | انتهت قبل {count} يوم | انتهت قبل أيام ({count}) |
| ar `settings.accounts.mailFoldersInboxAnd.other` | …و{count} مجلدات أخرى | …ومجلدات أخرى ({count}) |
| ar `settings.online.update.everyMinutes` (5, 15, 30) | كل {minutes} دقيقة | كل {minutes} د |
| ar `settings.online.update.everyHours` (2, 3…) | كل {hours} ساعة | كل {hours} س |
| ar `settings.widget.performance.pace.seconds` (2 to 30) | كل {seconds} ثانية | كل {seconds} ث |
| ro `dock.sports.tip.finishedDaysAgo.other` (2 to 30; "de zile" from 20) | Încheiat acum {count} zile | Încheiat acum câteva zile ({count}) |

**Limits.** Karpo still has two forms a pair. Russian's, Ukrainian's, Polish's and Czech's few and
many, Romanian's "de" and Arabic's dual, few and many are right only because each `.other` is worded
round them ("Элементов: {count}", "Elementy: {count}", "العناصر: {count}"); all 32 pairs and the 84
other texts with a number were read in ru, uk, pl, cs, ro and ar for this. A new text has to be worded
the same way, and nothing but a reader checks that.

**Tested.** `StringsTests.ASingularThatDoesNotSayItsCountIsSaidForExactlyOne` (en, uk at 1, 2, 5, 11,
21, 22, 31, 101, ru at 21, fr at 0 and 1, ja at 1), `ASingularThatSaysItsCountKeepsTheLanguagesRule`
(ru at 11, 21, 22), `ArabicAndRomanianCountsReadAtEveryCount`.

## §NEW-L5 The files' small mistakes, and the checks that hold them (2026-12-23)

**What was wrong**, found by reading all 39 translations against English by script:

- ur `settings.about.import.changeLine` and `.pins` kept English's "→" in a line that reads right to
  left, so "before → after" pointed from the new value to the old; Arabic and Persian already wrote "←".
- ar `widget.todo.deleteText` quoted with German's „…“; every other Arabic text uses «…».
- fa `dock.quick.wifi.wepKey` wrote one of its four numbers as a word ("پنج یا 13 … 10 یا 26").
- ko `dock.air.unreadable` and `dock.air.pollenNone` ended in a full stop where the label has none in
  English or in their Korean neighbours.
- sw wrote "Mipangilio" for both "Layouts" and "Settings", so the taskbar's menu had the same word
  twice (`core.barMenu.layouts`, `core.barMenu.windowsSettings`), and the licence's usage said
  "Settings" for "Layouts". Swahili's page already calls them "Mipangilio ya pau".

**What changed.** Those texts. Nothing else was wrong mechanically: no doubled spaces, no "..." for
"…", no control or replacement characters, every "…"-ended text "…"-ended in every language, every
shortcut written with the language's own key caps.

**Tested.** `StringFileTests`: `NoTextHasDoubledSpacesThreeDotsOrUnseenCharacters`,
`ATranslationEndsInAnEllipsisWhereEnglishDoes`, `AnArrowPointsTheWayTheLanguageReads`,
`AShortcutIsWrittenWithTheLanguagesOwnKeyCaps`, each over every file.

## §NEW-L6 Names in the language's own order, and a letter's other forms in a search (2026-12-23)

**What was wrong.** Lists by name were sorted with `StringComparer.CurrentCultureIgnoreCase`, the
invariant culture's in the dock, so by code point: "Österreich" and "Ägypten" after "Zypern" in the
holidays' countries, "Łódź" after "Zakopane", a font or an app with an accented first letter at the
end. And the search of the add list, the menus, Start and Windows search (`CatalogueSearch.Fold`) folded Latin's accents only:
"istanbul" did not find "İstanbul" (.NET's invariant casing leaves "İ"), "οδος" not "Οδός", "еще" not
"Ещё", and an Arabic word typed without its vowel marks or with a plain alef not the one written with
them.

**What changed.** `NameOrder` (Karpo.Core) compares with Windows' `CompareStringEx` in the language
Karpo speaks (`Languages.Tag`), case ignored, read at each comparison. It sorts the holidays'
countries (in the language their names are in), the fonts, the sports teams, Windows search's apps and
hits of equal score, the cast and VPN lists, the apps a pin offers, the faults' names and Gmail's
labels. `Fold` takes "İ" as "i", "ς" as "σ", "ё" as "е", Greek's accented vowels as plain ones, and
drops Arabic's vowel marks and tatweel, every alef a plain one. The contacts' own fold
(`ContactSearch.Fold`) takes "İ" and "ё" the same way: "ibrahim" finds "İbrahim".

**Limits.** Device lists that were ordinal on purpose (Wi-Fi names, Bluetooth, sound apps, network
adapters) stay so. There are still three folds (`CatalogueSearch.Fold`, `ContactSearch.Fold`,
`TimeZoneSearch.Fold`), each with its own table; making them one is housekeeping, not done here.

**Tested.** `NameOrderTests` (de, pl, tr, es, cs orders; case; nulls; "Here" following the language;
an unknown language; the countries in German). `CatalogueSearchTests.ALettersOtherFormsNeverDecide`,
`ContactSearchTests.ATurkishCapitalAndARussianYoAreFoundByTheLetterTyped`.
