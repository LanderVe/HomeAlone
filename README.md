# HomeAlone
Scare away potential burglars by turning your lights on using a schedule

## Schedules
The default schedule is `jobs.csv`. Start with `--party` to use `jobs.party.csv` instead: shared areas on at 17:00, off at 02:00, followed by the weekend morning routine from 08:00.

```
dotnet HomeAlone.dll --party
```

## Raspberry Pi
The app runs on `lander@192.168.0.234` in `/opt/home-alone`, using the .NET runtime in `/home/lander/.dotnet`. It has two services, defined in [deploy](deploy). Only one runs at a time: starting one stops the other.

| Mode | Start |
|---|---|
| Normal (`jobs.csv`) | `sudo systemctl start home-alone` |
| Party (`jobs.party.csv`) | `sudo systemctl start home-alone-party` |

Stop with `sudo systemctl stop home-alone home-alone-party`. Neither service starts at boot. Logs: `journalctl -u home-alone -u home-alone-party`.

The app does not catch up on missed times, so start it before the first event you want.

### Deploy
Run from the repository root in Git Bash. This needs an SSH key for the Pi.

1. Test: `dotnet test HomeAlone.slnx`
2. Publish (framework-dependent, ARM64):
   ```bash
   dotnet publish HomeAlone/HomeAlone.csproj -c Release -r linux-arm64 --no-self-contained -p:SelfContained=false -p:PublishSingleFile=true -o artifacts/pi
   ```
3. Check that the Pi has no local changes that would be overwritten, then back it up:
   ```bash
   ssh lander@192.168.0.234 'cat /opt/home-alone/jobs.csv' | diff --strip-trailing-cr - HomeAlone/jobs.csv
   ssh lander@192.168.0.234 'cp -a /opt/home-alone ~/home-alone-backup-$(date +%Y%m%d-%H%M)'
   ```
4. Note which service is running: `ssh lander@192.168.0.234 'systemctl is-active home-alone home-alone-party'`
5. Stop, copy, and start the service from step 4:
   ```bash
   ssh lander@192.168.0.234 'sudo systemctl stop home-alone home-alone-party'
   scp artifacts/pi/{HomeAlone,appsettings.json,jobs.csv,jobs.party.csv} lander@192.168.0.234:/opt/home-alone/
   ssh lander@192.168.0.234 'sudo systemctl start home-alone'
   ```
6. Check the log for `Using schedule` and `Scheduler ... started`. It can take half a minute to appear.

If a file in `deploy` changed, copy it to `/etc/systemd/system/` and run `sudo systemctl daemon-reload`.

## Personal Use
```sudo systemctl start home-alone
/opt/home-alone
pkill -f emulationstation
```