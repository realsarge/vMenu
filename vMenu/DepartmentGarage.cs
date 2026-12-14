using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CitizenFX.Core;
using MenuAPI;
using Newtonsoft.Json;
using static CitizenFX.Core.Native.API;

namespace vMenuClient
{
    internal static class DepartmentGarage
    {
        private static readonly Dictionary<string, TaskCompletionSource<string>> Pending = new();

        public static void Reply(string id, string result)
        {
            if (id != null && Pending.TryGetValue(id, out var request)) request.TrySetResult(result);
        }

        private static async Task<string> Request(string value)
        {
            if (Pending.Count >= 4) return null;
            var id = Guid.NewGuid().ToString("N");
            var completion = new TaskCompletionSource<string>();
            Pending[id] = completion;
            try
            {
                BaseScript.TriggerServerEvent("code6_selfmanage:garageRequest", id, value);
                var first = await Task.WhenAny(completion.Task, BaseScript.Delay(8000));
                return first == completion.Task ? completion.Task.Result : null;
            }
            finally
            {
                Pending.Remove(id);
            }
        }

        public static async Task<bool> CanSpawn(uint model)
        {
            var result = await Request(model.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (result == "allow") return true;
            Notify.Alert(GarageDenial.Explain(result));
            return false;
        }

        private sealed class VehicleRow
        {
            public string model { get; set; }
            public string label { get; set; }
        }

        public static void Attach(Menu parent, Func<uint, Task<int>> spawn)
        {
            var menu = new Menu("Game Center", "Гараж департамента");
            var button = new MenuItem("Гараж департамента", "Базовые машины, покупки и действующая аренда.") { Label = "→→→" };
            parent.AddMenuItem(button);
            MenuController.AddSubmenu(parent, menu);
            MenuController.BindMenuItem(parent, menu, button);
            var generation = 0;
            void Status(string message, string description = "")
            {
                menu.ClearMenuItems();
                menu.AddMenuItem(new MenuItem(message, description) { Enabled = false });
                menu.RefreshIndex();
            }
            Status("Загружаем гараж…");
            menu.OnMenuOpen += async _ =>
            {
                var ticket = ++generation;
                Status("Загружаем гараж…");
                var reply = await Request("list");
                if (ticket != generation) return;
                if (reply == null || !reply.StartsWith("[")) { Status("Гараж недоступен", GarageDenial.Explain(reply)); return; }
                List<VehicleRow> cars;
                try { cars = JsonConvert.DeserializeObject<List<VehicleRow>>(reply); }
                catch (JsonException) { Status("Гараж недоступен"); return; }
                if (cars == null || cars.Count == 0) { Status("Нет доступного транспорта", "Проверьте роль, условия и срок аренды в гараже Game Center."); return; }
                menu.ClearMenuItems();
                foreach (var car in cars)
                {
                    var model = (uint)GetHashKey(car.model);
                    var valid = IsModelInCdimage(model) && IsModelAVehicle(model);
                    var title = (car.label ?? car.model).Replace("~", "");
                    menu.AddMenuItem(new MenuItem(title, valid ? car.model : "Модель недоступна на сервере")
                        { ItemData = model, Enabled = valid });
                }
                menu.RefreshIndex();
            };
            menu.OnItemSelect += async (sender, item, index) =>
            {
                if (item.Enabled && item.ItemData is uint model) await spawn(model);
            };
        }
    }
}
