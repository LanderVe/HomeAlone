# HomeAlone
Scare away potential burglars by turning your lights on using a schedule

## Schedules
The default schedule is `jobs.csv`. Start with `--party` to use `jobs.party.csv` instead: shared areas on at 17:00, off at 02:00, followed by the weekend morning routine from 08:00.

```
dotnet HomeAlone.dll --party
```

## Personal Use
```sudo systemctl start home-alone
/opt/home-alone
pkill -f emulationstation
```