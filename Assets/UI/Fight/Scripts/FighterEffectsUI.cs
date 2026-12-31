using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class FighterEffectsUI
{
    private static void AddEffect(RectTransform parent, Move move, string abbreviation, string description,
        Color color, TMP_FontAsset font, Action<string> onHover)
    {
        GameObject icon = new GameObject("EffectIcon", typeof(RectTransform));
        icon.layer = parent.gameObject.layer;
        icon.transform.SetParent(parent, false);
        icon.AddComponent<FighterEffectIconUI>().Bind(
            FighterEffectIconUI.GetMoveIcon(move), abbreviation, description, color, font, onHover);
    }

    private static string GetDuration(Move move, int endingRound, int round)
    {
        if (IsPersistentEffect(move, endingRound))
        {
            return " / Persistent";
        }

        int remaining = endingRound - round;
        return $" / {remaining} round{(remaining == 1 ? "" : "s")} remaining";
    }

    private static string GetInitials(string value)
    {
        string initials = "";
        foreach (string word in value.Split(' '))
        {
            if (word.Length > 0)
            {
                initials += char.ToUpperInvariant(word[0]);
            }
            if (initials.Length == 2)
            {
                break;
            }
        }
        return initials;
    }

    private static bool IsPersistentEffect(Move move, int endingRound)
    {
        // Zero-duration moves stay active until explicitly removed by combat logic.
        return endingRound == int.MaxValue || (move != null && move.GetDuration() == 0);
    }

    public static int Populate(RectTransform parent, Fighter fighter, int round, TMP_FontAsset font,
        Action<string> onHover)
    {
        if (fighter == null)
        {
            return 0;
        }

        int count = 0;
        List<PowerUp> powerUps = fighter.GetPowerUps();
        if (powerUps != null)
        {
            foreach (PowerUp powerUp in powerUps)
            {
                if (powerUp == null)
                {
                    continue;
                }

                Move move = powerUp.GetPowerUpMove();
                int endingRound = powerUp.GetEndingRoundNumber();
                if (!IsPersistentEffect(move, endingRound) && endingRound <= round)
                {
                    continue;
                }

                string effectName = move != null ? move.GetName() : "Power Up";
                AddEffect(parent, move, GetInitials(effectName),
                    $"Power Up: {effectName}{GetDuration(move, endingRound, round)}", new Color(.45f, .85f, 1f), font, onHover);
                count++;
            }
        }

        List<Status> statuses = fighter.GetStatuses();
        if (statuses != null)
        {
            foreach (Status status in statuses)
            {
                if (status == null)
                {
                    continue;
                }

                Move move = status.GetMove();
                int endingRound = status.GetEndingRoundNumber();
                if (!IsPersistentEffect(move, endingRound) && endingRound <= round)
                {
                    continue;
                }

                string effectName = Util.EnumToText(status.GetStatusType());
                string source = move != null ? $" ({move.GetName()})" : "";
                AddEffect(parent, move, GetInitials(effectName),
                    $"Status: {effectName}{source}{GetDuration(move, endingRound, round)}", new Color(1f, .7f, .4f), font, onHover);
                count++;
            }
        }

        return count;
    }
}
