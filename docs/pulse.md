# Sunmeat.Pulse logging

[Українська](uk/pulse.md) · [README](../README.md)

Reference `Sunmeat.Guard.Pulse`. Call `result.LogToPulse(logger)` on a caller-configured logger to record error and warning counts. Validation failures use Warning level, and successful runs use Info. `result.ShowInPulse()` explicitly shows a bounded terminal panel with diagnostic text.
