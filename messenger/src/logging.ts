export enum LogLevel {
  /** Log level for very low severity diagnostic messages. */
  Trace = 0,
  /** Log level for low severity diagnostic messages. */
  Debug = 1,
  /** Log level for informational diagnostic messages. */
  Information = 2,
  /** Log level for diagnostic messages that indicate a non-fatal problem. */
  Warning = 3,
  /** Log level for diagnostic messages that indicate a failure in the current operation. */
  Error = 4,
  /** Log level for diagnostic messages that indicate a failure that will terminate the entire application. */
  Critical = 5,
  /** The highest possible log level. Used when configuring logging to indicate that no log messages should be emitted. */
  None = 6
}

/** An abstraction that provides a sink for diagnostic messages. */
export interface ILogger {
  /** Called by the framework to emit a diagnostic message.
   *
   * @param {LogLevel} logLevel The severity level of the message.
   * @param {string} message The message.
   */
  log(logLevel: LogLevel, message: string): void;
}

export class ConsoleLogger implements ILogger {
  private readonly _minLevel: LogLevel;

  // Public for testing purposes.
  public out: {
    error(message: any): void;
    warn(message: any): void;
    info(message: any): void;
    log(message: any): void;
  };

  constructor(minimumLogLevel: LogLevel) {
    this._minLevel = minimumLogLevel;
    this.out = console;
  }

  public log(logLevel: LogLevel, message: string): void {
    if (logLevel >= this._minLevel) {
      const msg = `[${new Date().toISOString()}] [messenger] ${
        LogLevel[logLevel]
      }: ${message}`;
      switch (logLevel) {
        case LogLevel.Critical:
        case LogLevel.Error:
          this.out.error(msg);
          break;
        case LogLevel.Warning:
          this.out.warn(msg);
          break;
        case LogLevel.Information:
          this.out.info(msg);
          break;
        default:
          // console.debug only goes to attached debuggers in Node, so we use console.log for Trace and Debug
          this.out.log(msg);
          break;
      }
    }
  }
}

export const Logger = new ConsoleLogger(LogLevel.Trace);
