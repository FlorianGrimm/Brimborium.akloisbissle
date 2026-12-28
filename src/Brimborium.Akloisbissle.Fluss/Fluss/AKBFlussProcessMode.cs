namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Living Mode
/// </summary>
public enum AKBFlussProcessMode {
    Running,
    Completing,
    Completed,
    Finished
}

public static class AKBFlussProcessModeE {
    extension(AKBFlussProcessMode processMode) {
        
        public bool IsRunning()
            => processMode is AKBFlussProcessMode.Running
            ;

        public bool IsRunningOrCompleting()
            => processMode is AKBFlussProcessMode.Running
            or AKBFlussProcessMode.Completing
            ;

        public bool IsCompletedOrFinished()
            => processMode is AKBFlussProcessMode.Completed
                    or AKBFlussProcessMode.Finished
            ;

        public void ThowIfNotRunning() {
            if (processMode is not AKBFlussProcessMode.Running) { 
                throw new AKBAlreadyDoneException(); 
            }
        }
    }
}