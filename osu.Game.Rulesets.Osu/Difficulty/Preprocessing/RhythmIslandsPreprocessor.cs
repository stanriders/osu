// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Game.Rulesets.Difficulty.Preprocessing;
using osu.Game.Rulesets.Osu.Objects;

namespace osu.Game.Rulesets.Osu.Difficulty.Preprocessing
{
    public static class RhythmIslandsPreprocessor
    {
        public static void PopulateIslands(List<DifficultyHitObject> difficultyHitObjects)
        {
            var islands = new List<Island>();

            Island? currIsland = null;
            Island? prevIsland = null;

            bool firstDeltaSwitch = false;

            foreach (var currObj in difficultyHitObjects)
            {
                var osuCurrObj = (OsuDifficultyHitObject)currObj;
                var osuPrevObj = (OsuDifficultyHitObject?)currObj.Previous();

                if (osuCurrObj.BaseObject is Spinner || osuPrevObj == null || osuPrevObj.BaseObject is Spinner)
                    continue;

                double currDelta = osuCurrObj.DeltaTime;
                double prevDelta = osuPrevObj.DeltaTime;

                double deltaDifference = Math.Abs(prevDelta - currDelta);
                double deltaDifferenceEpsilon = osuCurrObj.HitWindowGreat * 0.3;

                if (currIsland == null)
                {
                    // first island in a map
                    currIsland = new Island((int)currDelta, osuCurrObj.Index);
                    islands.Add(currIsland);

                    osuCurrObj.Island = currIsland;
                    osuCurrObj.IslandObjectIndex = currIsland.DeltaCount;
                    continue;
                }

                if (deltaDifference <= deltaDifferenceEpsilon)
                {
                    // island is still progressing
                    currIsland.AddDelta((int)currDelta);
                }
                else if (firstDeltaSwitch)
                {
                    prevIsland = currIsland;
                    currIsland = new Island((int)currDelta, osuCurrObj.Index)
                    {
                        PreviousIsland = prevIsland
                    };

                    islands.Add(currIsland);

                    if (prevDelta + deltaDifferenceEpsilon < currDelta) // we're slowing down, stop counting
                        firstDeltaSwitch = false;
                }
                else if (prevDelta > currDelta + deltaDifferenceEpsilon) // we're speeding up
                {
                    // Begin counting island until we change speed again.
                    firstDeltaSwitch = true;

                    // FIXME: prevIsland isn't updated here to preserve legacy values.
                    currIsland = new Island((int)currDelta, osuCurrObj.Index)
                    {
                        PreviousIsland = prevIsland
                    };

                    islands.Add(currIsland);
                }

                osuCurrObj.Island = currIsland;
                osuCurrObj.IslandObjectIndex = currIsland.DeltaCount;
            }
        }
    }
}
