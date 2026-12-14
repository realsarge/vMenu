using System;

namespace vMenuClient
{
    internal static class GarageDenial
    {
        private static string Department(string role) => role switch
        {
            "pd" => "LSPD / LSSD / BCSO",
            "hp" => "SAHP",
            "fd" => "Fire Department",
            "fib" => "FIB",
            "dot" => "DOT",
            "dispatch" => "Dispatch",
            "civ" => "Civilian",
            _ => ""
        };

        // The server sends a reason and at most the unmet catalog conditions.
        // Legacy servers return a bare deny. Never display an arbitrary response.
        internal static string Explain(string reply)
        {
            if (reply == null) return "Гараж не отвечает. Повторите попытку через несколько секунд.";
            var parts = reply.Split(new[] { '|' }, 4);
            if (parts.Length != 4 || parts[0] != "deny")
                return "Не удалось подтвердить доступ. Проверьте роль и условия в гараже Game Center.";
            var role = Department(parts[2]);
            var context = role.Length == 0 ? "текущем департаменте" : role;
            var other = Department(parts[3]);
            switch (parts[1])
            {
                case "starting": return "Гараж загружается. Повторите попытку через несколько секунд.";
                case "identity": return "Не удалось подтвердить персонажа и роль. Выберите персонажа и обновите роль в игре.";
                case "steam": return "Сервер не видит Steam. Запустите Steam и переподключитесь.";
                case "unlinked": return "Steam не привязан к активному профилю Code6. Проверьте привязку в Game Center.";
                case "ambiguous": return "К Steam привязано несколько активных профилей. Обратитесь к администрации.";
                case "membership": return $"Профиль не подтверждает членство в {context}. Проверьте выбранную роль и группы на форуме.";
                case "department": return $"В {context} этой модели нет." +
                    (other.Length > 0 ? $" Она есть в гараже {other}." : " Проверьте департамент в Game Center.");
                case "unlisted": return "Модель снята с выдачи. Откройте гараж Game Center и выберите доступный транспорт.";
                case "requirements":
                    var detail = parts[3];
                    if (detail.Length == 0 || detail.Length > 170 || detail.IndexOfAny(new[] { '~', '<', '>', '^', '\n', '\r' }) >= 0)
                        return $"Не выполнены условия доступа в {context}. Откройте карточку транспорта в Game Center.";
                    return $"В {context} не выполнено условие «{detail}».";
                case "rent": return "Нет действующей аренды. Арендуйте транспорт на месяц в гараже Game Center.";
                case "buy": return "Доступ не куплен. Оформите покупку в гараже Game Center.";
                case "paid": return "Нет покупки или действующей аренды. Оформите доступ в гараже Game Center.";
                case "busy": return "Гараж ещё проверяет предыдущий запрос. Дождитесь ответа и повторите попытку.";
                case "changed": return "Во время проверки изменились данные персонажа или гаража. Повторите попытку.";
                case "timeout": return "Game Center не ответил вовремя. Повторите попытку через несколько секунд.";
                default: return "Не удалось проверить доступ в Game Center. Попробуйте позже.";
            }
        }
    }
}
