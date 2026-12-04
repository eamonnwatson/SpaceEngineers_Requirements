# Space Engineers Requirements

Space Engineers Requirements is a command-line utility for converting a Space Engineers blueprint into a practical material and equipment report.

It has two main steps:

1. Reads the game's `.sbc` definition files and builds a local SQLite database containing blocks, components, blueprints, physical items, and production recipes.
2. Reads an exported Space Engineers blueprint and compares its cube grids against that database to calculate components, ingots, assemblers, and refineries needed to construct it.

The application does not modify Space Engineers or its installation data. It is intended to be run as a separate helper tool.

## What the application does

### Builds the requirements database

The `build` command reads the installed Space Engineers `Content\Data` files. It collects:

- Ammo magazines
- Physical items
- Components
- Crafting blueprints
- Cube blocks
- Production and refinery information

It then replaces `requirements.db` with a newly generated SQLite database. The database is recreated on every successful build, so no old game data remains mixed with the new definitions.

If no installation path is supplied, the application searches fixed drives for `SpaceEngineers.exe` in a `Bin64` directory.

### Parses a blueprint

The default command parses a blueprint `.sbc` file and produces a text report. The report can include:

- The blueprint grid name
- Cube blocks that could not be matched to the database
- The number of recognized blocks
- Components required
- Assemblers capable of producing those components
- Ingots required
- Refineries capable of producing those ingots
- Ore quantities for each refinery, where applicable

Each recognized block can contribute its components and production requirements to the final totals.

## Requirements

- .NET 10 SDK
- A Space Engineers installation for building the database
- A valid Space Engineers blueprint `.sbc` file for parsing
- Windows is the primary supported platform because the application locates `SpaceEngineers.exe` and reads Windows-style installation paths

## Build and run

Clone the repository and open `RequirementsUtility.sln`, or run the following commands from the repository root.

### Restore and build

```powershell
dotnet restore RequirementsUtility.sln
dotnet build RequirementsUtility.sln
```

The executable project is `src\SpaceEngineersRequirements\SpaceEngineersRequirements.csproj`. Its assembly name is `SE_REQ`.

### Run with `dotnet run`

The most direct way to run the application during development is:

```powershell
dotnet run --project src\SpaceEngineersRequirements\SpaceEngineersRequirements.csproj -- <arguments>
```

You can also run the built executable:

```powershell
cd src\SpaceEngineersRequirements\bin\Debug\net10.0
.\SE_REQ.exe <arguments>
```

The executable directory (or the directory from which you launch it) is important because `requirements.db` is stored in that working directory. Run the executable consistently from the same location to use the same database.

## Commands

Run command help with:

```powershell
.\SE_REQ.exe --help
```

### `build` — create or refresh the database

Let the application locate the game installation:

```powershell
.\SE_REQ.exe build
```

Or provide the Space Engineers installation directory explicitly:

```powershell
.\SE_REQ.exe build "C:\Program Files (x86)\Steam\steamapps\common\SpaceEngineers"
```

The supplied path must be the game installation root. The application automatically reads files beneath:

```text
<Space Engineers path>\Content\Data
```

During a build, the application:

1. Finds or validates the game installation.
2. Reads game data from `Content\Data`.
3. Maps ammo, components, physical items, blueprints, and cube blocks.
4. Deletes the previous `requirements.db`.
5. Creates a new SQLite database and saves the mapped data.

Run `build` whenever Space Engineers is updated or when its block/component definitions need to be refreshed.

### Parse a blueprint

The blueprint command is the application's default command, so a path can be supplied directly:

```powershell
.\SE_REQ.exe "C:\path\to\blueprint\bp.sbc"
```

For example, export or locate a local blueprint and pass its blueprint file explicitly:

```powershell
.\SE_REQ.exe "C:\Users\YourName\AppData\Roaming\SpaceEngineers\Blueprints\local\My Ship\bp.sbc"
```

Blueprint paths can be relative or absolute. The parser opens the specified file and searches it for `CubeGrid` XML elements.

## Parse command options

| Argument / option | Purpose |
|---|---|
| `<path>` | Required blueprint `.sbc` file to process. |
| `-c`, `--console` | Print the report to the terminal instead of writing a file. |
| `-f`, `--file <filename>` | Choose the text report filename. |

Examples:

Print the report to the console:

```powershell
.\SE_REQ.exe "C:\blueprints\My Ship\bp.sbc" --console
```

Write to a custom filename:

```powershell
.\SE_REQ.exe "C:\blueprints\My Ship\bp.sbc" --file "MyShipRequirements.txt"
```

Combine options:

```powershell
.\SE_REQ.exe "C:\blueprints\My Ship\bp.sbc" --console --file ignored.txt
```

`--console` takes precedence and does not create the file.

If no output filename is supplied, the application creates a file in the current working directory using:

```text
BP_<grid name>.txt
```

Characters that are invalid in Windows filenames are removed from the grid name.

## Database and report files

| File | Purpose |
|---|---|
| `requirements.db` | SQLite database containing parsed game definitions and recipes. |
| `BP_<grid name>.txt` | Default report filename generated from a blueprint. |
| Custom `.txt` file | Report name supplied with `-f` or `--file`. |

`requirements.db` must be created or refreshed before blueprint parsing can provide accurate block matching. Delete or rebuild the database if it is missing or generated from a different or outdated game version.

## Report contents

A generated report is plain text and may contain these sections:

- `Not Found Blocks` — Type IDs and subtype IDs that were in the blueprint but not matched to known cube blocks.
- `Components Used` — Components needed to build the matched blocks.
- `Assemblers Capable of Producing Components` — Production blocks capable of manufacturing the required components.
- `Ingots Needed` — Refined materials required by the component recipes.
- `Refineries Capable of Producing Ingots` — Refineries that can process the required ingots.
- `Ores Needed` — Ore quantities suggested for each applicable refinery recipe.
- `Stone Needed` — A stone quantity that can replace the separate nickel, silicon, and iron mining requirements.

Ore quantities are calculated for a bare refinery (using the refinery's material efficiency). A second column shows the amounts with 4 yield modules installed: each module multiplies yield by 2^(1/8), so a full set adds about 41.4%.

## Interactive mode

Run the application with **no arguments** to open the interactive menu:

```powershell
.\SE_REQ.exe
```

Menu flow:

1. **Main menu** — New recipe, Load recipe, Build / refresh database, Exit. If the database is missing, the menu offers to build it.
2. **New recipe** — enter a name and choose the assembler efficiency (x1 Realistic, x3, x10), then a grid size filter (Both, Large, Small).
3. **Recipe menu**
   - *Browse by category* — pick a category, multi-select blocks (space to toggle), then enter the quantity for each.
   - *Search blocks* — find blocks by display name or subtype.
   - *View recipe* / *Edit quantity / remove item*.
   - *Summary* — block types, total blocks, PCU and base build time.
   - *Save recipe* — saved as JSON in `recipes\<name>.json` in the working directory. Use *Load recipe* to open it again.
   - *Calculate requirements* — choose any combination of Components, Assemblers, Ingots, Refineries and Ores. If Ores is selected you choose the refinery used for the efficiency figures.
4. **Output** — any combination of Console (tables), text file, CSV, and JSON. Default filenames are `RECIPE_<name>.txt/.csv/.json`.

> **Note:** Ore amounts are based on a bare refinery. The "with yield modules" figure assumes all 4 module slots hold yield modules.

## Project structure

```text
src/
├── SpaceEngineersRequirements/  Command-line host, commands, settings, and console/report output
├── SpaceEngineers.Application/   Application queries, commands, models, and interfaces
├── SpaceEngineers.Data/          Domain entities and collections
├── SpaceEngineers.Parser/        SBC/XML parsing and game-data mapping
└── SpaceEngineers.Persistence/   Entity Framework Core and SQLite persistence
```

The solution uses Spectre.Console.Cli for commands, MediatR for application requests, FluentResults for operation results, and Entity Framework Core with SQLite for storage.

## Development in Visual Studio

1. Open `RequirementsUtility.sln`.
2. Set `SpaceEngineersRequirements` as the startup project if needed.
3. Build the solution.
4. Press F5 to run.

The project's launch profile supplies `-h`, so running in Visual Studio normally opens command help. Remove the arguments in `src\SpaceEngineersRequirements\Properties\launchSettings.json` to start the interactive menu, or pass arguments through the project debug properties to test another command.

## Troubleshooting

### `Space Engineers Not Found`

The automatic locator could not find a fixed-drive installation containing `Bin64\SpaceEngineers.exe`. Supply the installation root explicitly with:

```powershell
.\SE_REQ.exe build "C:\path\to\SpaceEngineers"
```

### `File` or directory parse errors

Confirm that:

- The blueprint path exists and points to a file, not a directory.
- The file is an actual Space Engineers `.sbc` blueprint.
- The database was built successfully before parsing.

### Missing or incorrect blocks

- Rebuild the database after a Space Engineers update.
- Confirm that the installation path points to the matching game version.
- Check the report's `Not Found Blocks` section for blocks that could not be matched.

### Database location surprises

The SQLite connection is defined relative to the process working directory:

```text
Data Source=requirements.db
```

If you launch from different directories, you may create or use separate databases. Launch from a consistent directory or verify the database location with `Get-Location` in PowerShell.
