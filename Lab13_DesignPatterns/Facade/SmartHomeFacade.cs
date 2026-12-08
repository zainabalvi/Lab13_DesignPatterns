namespace Lab13_DesignPatterns.Facade
{
    // Facade Class (Structural pattern)
    // Hides four smart-home subsystems behind one simple method.
    public class SmartHomeFacade
    {
        private readonly SecuritySystem security = new SecuritySystem();
        private readonly LightingSystem lights = new LightingSystem();
        private readonly AirConditioner airConditioner = new AirConditioner();
        private readonly MusicSystem music = new MusicSystem();

        public void ArriveHome()
        {
            security.DisarmAlarm();
            lights.TurnOnLights();
            airConditioner.SetTemperature(24);
            music.PlayMusic();
        }
    }
}
