# User Guide

## Starting the application
Run `FitnessTracker.exe` (or press F5 in Visual Studio). On the first start the database is
created and 10 sample exercises are added.

The left sidebar switches between the pages. The active page is highlighted.

## Dashboard
Shows your key numbers: workouts this week, total workouts, total volume (kg), your weekly streak
(consecutive weeks with at least one workout) and your favourite exercise. The chart shows training
volume for the last 8 weeks, and the list shows your personal records (heaviest weight per exercise).

![Dashboard](screenshots/01-dashboard.png)

## Exercises
![Exercises](screenshots/02-exercises.png)

![Add exercise dialog](screenshots/03-exercise-add.png)

- **Add**: opens a dialog. Name and muscle group are required; names must be unique.
- **Edit**: select a row and click Edit (or double-click the row).
- **Delete**: select a row and click Delete. An exercise that is used in a workout cannot be deleted.
- **Search** by name or equipment, and **filter** by muscle group.
- **Sort**: click a column header (click again to reverse).

## Workouts
1. Click **Add**.
2. Choose the date (not in the future), duration and optional notes.
3. Pick an exercise, enter sets, reps and weight, click **Add exercise**. Repeat for every exercise.
4. To change a row (for example the weight), double-click it. Its values move into the boxes above
   and the button changes to **Update**. Edit them and click **Update**.
5. Remove a wrong row with **Remove selected**.
6. Click **Save workout** (at least one exercise is required).

![Workout editor](screenshots/05-workout-editor.png)

Use **Edit** / **Delete** on the list, filter by date range, or search by exercise name or notes.
"Clear filters" resets everything.

![Workouts](screenshots/04-workouts.png)

## Progress
- **Exercise progress** tab: choose an exercise and what to show (max weight or total volume). Your personal record is displayed next to the filters.
- **Body weight** tab: enter a date and weight and click Add. Select an entry and click Delete selected to remove it.

![Exercise progress](screenshots/06-progress.png)

![Body weight](screenshots/09-body-weight.png)

## Reports
Choose a period (7, 30, 90 days or all time) to see per-exercise statistics (times performed, max weight, total volume).

- **Export workouts**: saves all workouts as CSV or JSON.
- **Export exercises**: saves the exercise list as CSV or JSON.
- **Import exercises**: loads exercises from a CSV or JSON file. Duplicates are skipped and the result is reported.
  CSV format (first line is the header):
  ```
  Name,MuscleGroup,Equipment
  Lunge,Legs,Dumbbell
  ```

![Reports](screenshots/07-reports.png)

## Help / About
Short help text and the location of the database file.

![Help / About](screenshots/08-about.png)

## Troubleshooting
- *"The database could not be opened"*: make sure you can write to `%LocalAppData%\FitnessTracker`.
- *Export fails*: the target file may be open in another program (e.g. Excel). Close it and try again.
- To start from scratch, close the app and delete `%LocalAppData%\FitnessTracker\fitness.db`.
