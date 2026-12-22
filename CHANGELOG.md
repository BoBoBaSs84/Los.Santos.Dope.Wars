# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
Release tags carry a build revision as a fourth number (for example `v1.2.0.974-beta`); this changelog lists releases by `MAJOR.MINOR.PATCH`.

## [Unreleased]

### Changed

- Development builds now carry a date-stamped patch number (`yy` plus the day of the year, for example `1.2.26356.742`), so two local builds of different days no longer report the same version. Release builds are unaffected: the CD workflow passes `-p:Version` from the pushed tag.

## [1.2.0] - 2026-12-04

### Fixed

- A save that fails to load is no longer overwritten by the next autosave ([#353](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/353)).
- Saving writes to a temporary file and swaps it in, so a crash mid-save no longer corrupts `LSDW.sav`; a locked or read-only save shows a ticker message instead of aborting the script ([#354](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/354)).
- A taco session no longer aborts the script when two customers finish in the same tick on the last drug ([#355](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/355)).
- Drugs found in a delivered stash van are now in the save file right away ([#356](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/356)).
- Getting arrested now reliably confiscates the carried drugs when `[Police] LoseDrugsWhenBusted` is on ([#357](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/357)).
- Van stealing forgets cars that are gone, so tracking no longer slows down over a long session and a recycled handle can no longer mark an unrelated vehicle as a stash van ([#358](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/358)).
- Stealing a stash van can raise the wanted level but no longer lowers it ([#359](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/359)).
- The cost basis is now the amount-weighted average of what the carried drugs cost, so a cheap top-up buy no longer earns XP on a sale that lost money ([#360](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/360)).
- Confirming a sale of 0 units now backs out of the window like a 0-unit purchase, instead of rolling a police bust and writing a save ([#361](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/361)).
- Loading an earlier story save no longer freezes market restocks and dealer cooldowns until the in-game clock catches up ([#362](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/362)).
- Stash van loot can now fill the last free bag slot ([#365](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/365)).
- Leaving the taco van now ends the session, shows the takings and stops local gangs treating the player as an enemy ([#366](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/366)).
- `[Economy] TacoPropertyPrice`, `TacoMaxMarkupPercent` and `XpMultiplierPercent` and `[Dealers] CooldownDays` are now range-checked on load, so a negative price no longer pays the player and a huge XP multiplier no longer aborts the script on a sale ([#367](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/367)).
- A ped or vehicle model that fails to stream in no longer hangs the whole script; the dealer or taco van spawn is skipped and retried on a later tick ([#368](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/368)).
- The taco van now always respawns when the player returns to the property after driving away ([#369](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/369)).
- The taco van and property hints now name the configured `[Keys] TacoSession` / `BuyProperty` key instead of the default ([#370](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/370)).
- The BUY amount selector now stops at what the player can afford, instead of letting them dial in more and refusing at confirm ([#371](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/371)).

### Changed

- First stable release: Release builds no longer carry the `Beta` version suffix.
- Issue templates migrated to GitHub issue forms.
- `SaveService` and `SettingsService` read and write through the generated `IFileProvider`, and `SaveService` takes the dealers, the market and the save directory as constructor arguments, so the guard that keeps an unreadable save from being overwritten is now covered by a test (using Moq) ([#363](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/363)).
- `TacoMinigame` reads the carried total from `PlayerStash.Bag` instead of re-summing the stash in five places ([#364](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/issues/364)).
- Releases are cut by pushing a version tag (for example `v1.2.1.100-beta`); the tag sets the assembly version and the release notes come from the matching `CHANGELOG.md` section.
- The trade tests stub the renderer with `Mock.Of<ITradeRenderer>()`; the hand-written `FakeTradeRenderer`, whose draw counters no test read, is gone.
- Dependency updates: .NET SDK 10.0.404, MSTest.Sdk 4.5.3, BB84.SourceGenerators 2.9.1118.

## [1.2.0-beta] - 2026-11-06

Complete reimplementation of the mod ([#338](https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/pull/338)).

### Added

- 50 fixed street dealer spots across Los Santos and Blaine County, optionally hidden until discovered.
- Armed, armoured dealers that turn hostile when attacked, scatter at a wanted level and stay dead for a configurable cooldown.
- Six drugs with a market that is re-dealt every 24 in-game hours (configurable); each dealer's price and buying appetite follow from his share of the supply.
- A 15% dealer cut on both sides of every trade.
- Special offers: a dealer dumping a drug cheap or paying over the odds, announced by an anonymous tip.
- Buy/sell menu that opens when the player walks up to a dealer, with a good-deal indicator against the price paid.
- A bag that grows with the player's level, and confiscation of the carried stash on death or arrest.
- Police setups: a chance that a completed trade calls in a 2-star wanted level.
- XP from profitable sales only, 100 levels and perk unlocks every tenth level.
- Van stealing (level 10): parked vans carrying a hidden stash, delivered to the nearest safe house.
- Taco Bomb drug front (level 20): sell from the taco van to customers at a markup.
- Autosave to `scripts\LSDW.sav` and a commented, range-checked `scripts\LSDW.ini`.

### Changed

- Solution migrated from `.sln` to `.slnx`.
- Build moved to .NET SDK 10 with central package management.
- Many dependency updates (LemonUI.SHVDN3, MSTest, FluentAssertions, coverlet, GitHub Actions).

## [1.1.0-beta] - 2022-09-03

Covers releases `v1.1.8276.32070-beta` (2022-08-29) and `v1.1.8281.27092-beta` (2022-09-03).

### Added

- Warehouses for each character.
- Drug lords.
- Drug van mission.
- More flexible logging.

### Changed

- ScriptHookVDotNet3 updated from 3.4.0 to 3.5.1.

### Fixed

- Drug dealers acting like dead puppets.
- Drug money being added instead of set.

## [1.1.0-alpha] - 2022-07-13

### Added

- Buy and sell menu.
- Extended configuration.

## [1.0.0-alpha] - 2022-06-30

Covers releases `v1.0.x.x-alpha` (2022-06-29) and `v1.0.8216.30337-alpha` (2022-06-30). First release.

### Added

- Reward system.

### Fixed

- Menu fixes.

[Unreleased]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/compare/v1.2.0.877...HEAD
[1.2.0]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/compare/v1.2.0.974-beta...v1.2.0.877
[1.2.0-beta]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/compare/v1.1.8281.27092-beta...v1.2.0.974-beta
[1.1.0-beta]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/compare/v1.1.8229.34264-alpha...v1.1.8281.27092-beta
[1.1.0-alpha]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/compare/v1.0.8216.30337-alpha...v1.1.8229.34264-alpha
[1.0.0-alpha]: https://github.com/BoBoBaSs84/Los.Santos.Dope.Wars/releases/tag/v1.0.8216.30337-alpha
