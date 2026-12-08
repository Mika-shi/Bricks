using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public static class StarterSets
    {
        public static List<LegoSetDefinition> CreateAllSets()
        {
            return new List<LegoSetDefinition>
            {
                CreateDuckSet(),
                CreateRocketSet(),
                CreateCottageSet(),
                CreateRobotSet(),
                CreateLighthouseSet()
            };
        }

        private static LegoSetDefinition CreateDuckSet()
        {
            var set = new LegoSetDefinition
            {
                id = "duck",
                titleRu = "Жёлтый утёнок",
                subtitleRu = "Классическая фигурка из 15 деталей"
            };

            set.steps.Add(new InstructionStep
            {
                stepNumber = 1,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.Orange), new Vector3Int(4, 0, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.Orange), new Vector3Int(5, 0, 5), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 2,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.Yellow), new Vector3Int(4, 1, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.Yellow), new Vector3Int(5, 1, 5), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 3,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 4, 2, 1, BrickColor.Yellow), new Vector3Int(3, 4, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 4,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 3, 3, BrickColor.Yellow), new Vector3Int(4, 5, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 1, 2, 1, BrickColor.Yellow), new Vector3Int(3, 5, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 1, 2, 1, BrickColor.Yellow), new Vector3Int(6, 5, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 5,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Yellow), new Vector3Int(4, 8, 2), 2),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.Yellow), new Vector3Int(4, 8, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 6,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.Orange), new Vector3Int(4, 11, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 1, 3, BrickColor.Yellow), new Vector3Int(4, 11, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 7,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.EyeBrick, 1, 1, 3, BrickColor.White), new Vector3Int(4, 12, 5), 3),
                    new SetPlacement(new BrickSpec(BrickShape.EyeBrick, 1, 1, 3, BrickColor.White), new Vector3Int(5, 12, 5), 1),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 1, 1, BrickColor.Yellow), new Vector3Int(4, 14, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Yellow), new Vector3Int(4, 15, 4), 0)
                }
            });

            return set;
        }

        private static LegoSetDefinition CreateRocketSet()
        {
            var set = new LegoSetDefinition
            {
                id = "rocket",
                titleRu = "Мини-ракета",
                subtitleRu = "Космический шаттл из 15 деталей"
            };

            set.steps.Add(new InstructionStep
            {
                stepNumber = 1,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(3, 0, 4), 1),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(5, 0, 5), 1),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(4, 0, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(5, 0, 3), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 2,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 2, 2, 1, BrickColor.DarkGrey), new Vector3Int(4, 1, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 3,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.Red), new Vector3Int(3, 2, 4), 3),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.Red), new Vector3Int(5, 2, 5), 1),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.Red), new Vector3Int(4, 2, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.Red), new Vector3Int(5, 2, 3), 2)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 4,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.White), new Vector3Int(4, 5, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 5,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.Cyan), new Vector3Int(4, 8, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.White), new Vector3Int(4, 9, 4), 0)
                }
            });

            set.steps.Add(new InstructionStep
            {
                stepNumber = 6,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.Red), new Vector3Int(4, 12, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(4, 13, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 2, 1, 1, BrickColor.White), new Vector3Int(4, 16, 4), 0)
                }
            });

            return set;
        }

        private static LegoSetDefinition CreateCottageSet()
        {
            var set = new LegoSetDefinition
            {
                id = "cottage",
                titleRu = "Уютный домик",
                subtitleRu = "Домик с красной крышей и трубой"
            };

            // Step 1: Foundation, garden & stone path
            set.steps.Add(new InstructionStep
            {
                stepNumber = 1,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.DarkGrey), new Vector3Int(3, 0, 2), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.DarkGrey), new Vector3Int(5, 0, 2), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 2, 1, 1, BrickColor.LightGrey), new Vector3Int(4, 0, 6), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.Lime), new Vector3Int(2, 0, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.Lime), new Vector3Int(2, 1, 5), 0)
                }
            });

            // Step 2: First layer of walls (doorway open at front)
            set.steps.Add(new InstructionStep
            {
                stepNumber = 2,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 4, 1, 3, BrickColor.White), new Vector3Int(3, 1, 2), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 2, 3, BrickColor.White), new Vector3Int(3, 1, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 2, 3, BrickColor.White), new Vector3Int(6, 1, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.White), new Vector3Int(3, 1, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.White), new Vector3Int(6, 1, 5), 0)
                }
            });

            // Step 3: Second layer of walls & side windows
            set.steps.Add(new InstructionStep
            {
                stepNumber = 3,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 4, 1, 3, BrickColor.White), new Vector3Int(3, 4, 2), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 2, 3, BrickColor.Cyan), new Vector3Int(3, 4, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 2, 3, BrickColor.Cyan), new Vector3Int(6, 4, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.White), new Vector3Int(3, 4, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.White), new Vector3Int(6, 4, 5), 0)
                }
            });

            // Step 4: Roof support plates (bridges doorway)
            set.steps.Add(new InstructionStep
            {
                stepNumber = 4,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 4, 1, 1, BrickColor.White), new Vector3Int(3, 7, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 4, 1, 1, BrickColor.White), new Vector3Int(3, 7, 2), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.White), new Vector3Int(3, 7, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.White), new Vector3Int(6, 7, 3), 0)
                }
            });

            // Step 5: Sloped red roof
            set.steps.Add(new InstructionStep
            {
                stepNumber = 5,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(3, 8, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(5, 8, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(3, 8, 2), 2),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(5, 8, 2), 2)
                }
            });

            // Step 6: Roof ridge & chimney
            set.steps.Add(new InstructionStep
            {
                stepNumber = 6,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 4, 2, 1, BrickColor.Red), new Vector3Int(3, 11, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 2, 2, 1, BrickColor.Red), new Vector3Int(3, 12, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 1, 2, 1, BrickColor.Red), new Vector3Int(6, 12, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 1, 1, 1, BrickColor.Red), new Vector3Int(5, 12, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.DarkGrey), new Vector3Int(5, 12, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.LightGrey), new Vector3Int(5, 15, 3), 0)
                }
            });

            return set;
        }

        private static LegoSetDefinition CreateRobotSet()
        {
            var set = new LegoSetDefinition
            {
                id = "robot",
                titleRu = "Ретро-робот",
                subtitleRu = "Дружелюбный бот с антенной"
            };

            // Step 1: Boots
            set.steps.Add(new InstructionStep
            {
                stepNumber = 1,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(3, 0, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 1, 2, 1, BrickColor.DarkGrey), new Vector3Int(6, 0, 4), 0)
                }
            });

            // Step 2: Legs
            set.steps.Add(new InstructionStep
            {
                stepNumber = 2,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.Blue), new Vector3Int(3, 1, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.Blue), new Vector3Int(6, 1, 4), 0)
                }
            });

            // Step 3: Hip plate & lower torso with arms
            set.steps.Add(new InstructionStep
            {
                stepNumber = 3,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 4, 2, 1, BrickColor.LightGrey), new Vector3Int(3, 4, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.LightGrey), new Vector3Int(4, 5, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.DarkGrey), new Vector3Int(3, 5, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.DarkGrey), new Vector3Int(6, 5, 4), 0)
                }
            });

            // Step 4: Chest screen & shoulders
            set.steps.Add(new InstructionStep
            {
                stepNumber = 4,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 1, 3, BrickColor.LightGrey), new Vector3Int(4, 8, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 1, 3, BrickColor.Cyan), new Vector3Int(4, 8, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.LightGrey), new Vector3Int(3, 8, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 1, 1, 3, BrickColor.LightGrey), new Vector3Int(6, 8, 4), 0)
                }
            });

            // Step 5: Neck & shoulder beacons
            set.steps.Add(new InstructionStep
            {
                stepNumber = 5,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.DarkGrey), new Vector3Int(4, 11, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.Red), new Vector3Int(3, 11, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.Red), new Vector3Int(6, 11, 4), 0)
                }
            });

            // Step 6: Head & eyes
            set.steps.Add(new InstructionStep
            {
                stepNumber = 6,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 1, 3, BrickColor.LightGrey), new Vector3Int(4, 12, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.EyeBrick, 1, 1, 3, BrickColor.White), new Vector3Int(4, 12, 5), 0),
                    new SetPlacement(new BrickSpec(BrickShape.EyeBrick, 1, 1, 3, BrickColor.White), new Vector3Int(5, 12, 5), 0)
                }
            });

            // Step 7: Helmet & antenna
            set.steps.Add(new InstructionStep
            {
                stepNumber = 7,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.DarkGrey), new Vector3Int(4, 15, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.Red), new Vector3Int(4, 16, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.Yellow), new Vector3Int(4, 17, 4), 0)
                }
            });

            return set;
        }

        private static LegoSetDefinition CreateLighthouseSet()
        {
            var set = new LegoSetDefinition
            {
                id = "lighthouse",
                titleRu = "Маяк у моря",
                subtitleRu = "Морской маяк на скале"
            };

            // Step 1: Sea & rocky island base
            set.steps.Add(new InstructionStep
            {
                stepNumber = 1,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.Blue), new Vector3Int(2, 0, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.DarkGrey), new Vector3Int(4, 0, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.Blue), new Vector3Int(6, 0, 3), 0)
                }
            });

            // Step 2: Cliff rocks
            set.steps.Add(new InstructionStep
            {
                stepNumber = 2,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.DarkGrey), new Vector3Int(4, 1, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.DarkGrey), new Vector3Int(2, 1, 4), 3),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 1, 2, 3, BrickColor.DarkGrey), new Vector3Int(6, 1, 4), 1)
                }
            });

            // Step 3: Tower lower stripes
            set.steps.Add(new InstructionStep
            {
                stepNumber = 3,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.Red), new Vector3Int(4, 4, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.White), new Vector3Int(4, 7, 4), 0)
                }
            });

            // Step 4: Tower upper stripes
            set.steps.Add(new InstructionStep
            {
                stepNumber = 4,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.Red), new Vector3Int(4, 10, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.White), new Vector3Int(4, 13, 4), 0)
                }
            });

            // Step 5: Balcony deck
            set.steps.Add(new InstructionStep
            {
                stepNumber = 5,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.DarkGrey), new Vector3Int(3, 16, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 4, 1, BrickColor.DarkGrey), new Vector3Int(5, 16, 3), 0)
                }
            });

            // Step 6: Beacon lamp & railing posts
            set.steps.Add(new InstructionStep
            {
                stepNumber = 6,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Brick, 2, 2, 3, BrickColor.Yellow), new Vector3Int(4, 17, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.DarkGrey), new Vector3Int(3, 17, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.DarkGrey), new Vector3Int(6, 17, 3), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.DarkGrey), new Vector3Int(3, 17, 6), 0),
                    new SetPlacement(new BrickSpec(BrickShape.RoundPlate, 1, 1, 1, BrickColor.DarkGrey), new Vector3Int(6, 17, 6), 0)
                }
            });

            // Step 7: Red roof
            set.steps.Add(new InstructionStep
            {
                stepNumber = 7,
                placements = new List<SetPlacement>
                {
                    new SetPlacement(new BrickSpec(BrickShape.Plate, 2, 2, 1, BrickColor.Red), new Vector3Int(4, 20, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Slope, 2, 2, 3, BrickColor.Red), new Vector3Int(4, 21, 4), 0),
                    new SetPlacement(new BrickSpec(BrickShape.Tile, 2, 1, 1, BrickColor.Red), new Vector3Int(4, 24, 4), 0)
                }
            });

            return set;
        }
    }
}
