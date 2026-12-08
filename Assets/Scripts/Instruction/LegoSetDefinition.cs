using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    [Serializable]
    public struct SetPlacement
    {
        public BrickSpec spec;
        public Vector3Int gridPos;
        public int rotationSteps;

        public SetPlacement(BrickSpec spec, Vector3Int gridPos, int rotationSteps = 0)
        {
            this.spec = spec;
            this.gridPos = gridPos;
            this.rotationSteps = ((rotationSteps % 4) + 4) % 4;
        }
    }

    [Serializable]
    public class InstructionStep
    {
        public int stepNumber;
        public List<SetPlacement> placements = new List<SetPlacement>();
    }

    [Serializable]
    public class LegoSetDefinition
    {
        public string id;
        public string titleRu;
        public string subtitleRu;
        public List<InstructionStep> steps = new List<InstructionStep>();

        public int TotalBrickCount
        {
            get
            {
                int count = 0;
                foreach (var s in steps)
                    count += s.placements.Count;
                return count;
            }
        }

        public List<SetPlacement> GetAllStepsFlattened()
        {
            var all = new List<SetPlacement>();
            foreach (var s in steps)
                all.AddRange(s.placements);
            return all;
        }

        public Dictionary<BrickSpec, int> GetPartCountsForStep(int stepIndex)
        {
            var counts = new Dictionary<BrickSpec, int>();
            if (stepIndex < 0 || stepIndex >= steps.Count) return counts;

            foreach (var p in steps[stepIndex].placements)
            {
                if (counts.TryGetValue(p.spec, out int existing))
                    counts[p.spec] = existing + 1;
                else
                    counts[p.spec] = 1;
            }
            return counts;
        }
    }
}
