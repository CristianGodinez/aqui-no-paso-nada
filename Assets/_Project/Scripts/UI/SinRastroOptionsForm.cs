using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;

namespace AquiNoPasoNada.UI
{
    public static class SinRastroOptionsForm
    {
        public static void Load(GameOptionsService service,SinRastroView view,float defaultSensitivity=.1f)
        {
            GameOptions options=service.Current;
            view.Sensitivity.value=options.customSensitivity?options.sensitivity:defaultSensitivity;
            view.Master.value=options.master; view.Effects.value=options.effects; view.Music.value=options.music; view.Fullscreen.isOn=options.fullscreen;
        }
        public static bool Save(GameOptionsService service,SinRastroView view,FirstPersonController player,out string error)
        {
            var options=new GameOptions { customSensitivity=true,sensitivity=view.Sensitivity.value,master=view.Master.value,effects=view.Effects.value,music=view.Music.value,fullscreen=view.Fullscreen.isOn };
            return service.TrySave(options,player,out error);
        }
    }
}
