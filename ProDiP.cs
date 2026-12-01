using Sandbox.Game.EntityComponents;
using Sandbox.ModAPI.Ingame;
using Sandbox.ModAPI.Interfaces;
using SpaceEngineers.Game.ModAPI.Ingame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using VRage;
using VRage.Collections;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.ObjectBuilders.Definitions;
using VRageMath;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        //Πρόγραμμα Διαχείρισης Πόρων (ΠροΔιΠ)
        //Change the value of these variables to change the LCD colours. Valid vallues include:
        //Color.Blue;
        //Color.Black;
        //Color.Red;
        //Color.DarkBlue;
        //Color.DarkRed;
        //Color.Green;
        //Color.DarkGreen;
        //Color.Yellow;
        //Color.LightYellow;
        //Color.Purple;
        //Color.MediumPurple;
        //Color.Pink;
        //Color.DeepPink;
        //Color.Brown;
        //Color.RosyBrown;
        //And many many others.
        //You can also use RGBA values by replacing for example Color.Blue with
        //new Color(r,g,b,a);

        Color lettersColour = Color.Orange;
        Color headerColour = Color.Red;
        Color backgroundColour = Color.Black;

        //Change the value of these to change the size of the text on the LCD.
        double letterSize = 0.8;

        double headerSize = 1;



        //DO NOT ALTER ANYTHING BEYOND THIS POINT
        List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
        Dictionary<string, MyFixedPoint> ingotsFinal = new Dictionary<string, MyFixedPoint>();
        Dictionary<string, MyFixedPoint> oresFinal = new Dictionary<string, MyFixedPoint>();
        Dictionary<string, MyFixedPoint> componentsFinal = new Dictionary<string, MyFixedPoint>();
        List<IMyTextPanel> oresLCD = new List<IMyTextPanel>();
        List<IMyTextPanel> ingotsLCD = new List<IMyTextPanel>();
        List<IMyTextPanel> componentsLCD = new List<IMyTextPanel>();

        int blockRefreshCnt = 0;
        List<MyInventoryItem> resources = new List<MyInventoryItem>();
        

        public Program()
        {
            //Constructor
            Runtime.UpdateFrequency = UpdateFrequency.Update100;
            
            GridTerminalSystem.GetBlocksOfType<IMyTerminalBlock>(blocks, block => block.HasInventory);

            oresLCD.Clear();
            ingotsLCD.Clear();
            componentsLCD.Clear();
            GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(oresLCD, dis => dis.CustomName.Contains("OresDisplay"));
            GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(ingotsLCD, dis => dis.CustomName.Contains("IngotsDisplay"));
            GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(componentsLCD, dis => dis.CustomName.Contains("ComponentsDisplay"));
            if (oresLCD.Count == 0 && ingotsLCD.Count == 0 && componentsLCD.Count == 0)
            {
                Echo("Error: No LCD contains 'OresDisplay', 'IngotsDisplay' or 'ComponentsDisplay' in the name.");
                return;
            }
            else if (oresLCD.Count == 0)
            {
                Echo("Warning: LCD for Ores is missing. Please add 'OresDisplay' to the name of an LCD");
            }
            else if (ingotsLCD.Count == 0)
            {
                Echo("Warning: LCD for Ingots is missing. Please add 'IngotsDisplay' to the name of an LCD");
            }
            else if (componentsLCD.Count == 0)
            {
                Echo("Warning: LCD for Components is missing. Please add 'ComponentsDisplay' to the name of an LCD");
            }
        }

        public void Save()
        {
            // Called when the program needs to save its state. Use
            // this method to save your state to the Storage field
            // or some other means. 
            // 
            // This method is optional and can be removed if not
            // needed.
        }

        public void Main(string argument, UpdateType updateSource)
        {
            oresFinal.Clear();
            ingotsFinal.Clear();
            componentsFinal.Clear();
            blockRefreshCnt++;
            if (blockRefreshCnt % 10 == 0)  //Make sure it runs once every 10 ticks.
            {
                GridTerminalSystem.GetBlocksOfType<IMyTerminalBlock>(blocks, block => block.HasInventory);
                oresLCD.Clear();
                ingotsLCD.Clear();
                componentsLCD.Clear();
                GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(oresLCD, dis => dis.CustomName.Contains("OresDisplay"));
                GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(ingotsLCD, dis => dis.CustomName.Contains("IngotsDisplay"));
                GridTerminalSystem.GetBlocksOfType<IMyTextPanel>(componentsLCD, dis => dis.CustomName.Contains("ComponentsDisplay"));
                if (oresLCD.Count == 0 && ingotsLCD.Count == 0 && componentsLCD.Count == 0)
                {
                    Echo("Error: No LCD contains 'OresDisplay', 'IngotsDisplay' or 'ComponentsDisplay' in the name.");
                    return;
                }
                else if (oresLCD.Count == 0)
                {
                    Echo("Warning: LCD for Ores is missing. Please add 'OresDisplay' to the name of an LCD");
                }
                else if (ingotsLCD.Count == 0)
                {
                    Echo("Warning: LCD for Ingots is missing. Please add 'IngotsDisplay' to the name of an LCD");
                }
                else if (componentsLCD.Count == 0)
                {
                    Echo("Warning: LCD for Components is missing. Please add 'ComponentsDisplay' to the name of an LCD");
                }
            }

            //Find ores, ingots and components.
            foreach (IMyTerminalBlock block in blocks)
            {
                for(int i = 0; i < block.InventoryCount; i++) 
                {
                    IMyInventory inv = block.GetInventory(i);
                    if (inv.ItemCount < 1)
                    {
                        continue;
                    }
                    resources.Clear();
                    inv.GetItems(resources, item => item.Type.TypeId == "MyObjectBuilder_Ore" || item.Type.TypeId == "MyObjectBuilder_Ingot" || 
                    item.Type.TypeId == "MyObjectBuilder_Component");
                    foreach (MyInventoryItem resource in resources)
                    {
                        if (resource.Type.TypeId.Equals("MyObjectBuilder_Ore"))
                        {
                            if (!oresFinal.ContainsKey(resource.Type.SubtypeId))
                            {
                                oresFinal[resource.Type.SubtypeId] = 0;
                            }
                            oresFinal[resource.Type.SubtypeId] += resource.Amount;
                        }
                        else if (resource.Type.TypeId.Equals("MyObjectBuilder_Ingot"))
                        {
                            if (!ingotsFinal.ContainsKey(resource.Type.SubtypeId))
                            {
                                ingotsFinal[resource.Type.SubtypeId] = 0;
                            }
                            ingotsFinal[resource.Type.SubtypeId] += resource.Amount;
                        }
                        else if (resource.Type.TypeId.Equals("MyObjectBuilder_Component"))
                        {
                            if (!componentsFinal.ContainsKey(resource.Type.SubtypeId))
                            {
                                componentsFinal[resource.Type.SubtypeId] = 0;
                            }
                            componentsFinal[resource.Type.SubtypeId] += resource.Amount;
                        }
                    }
                }
            }

            //Show ores on LCDs
            if (oresLCD.Count != 0)
            {
                foreach (IMyTextPanel lcd in oresLCD)
                {
                    DrawLCD(lcd, "Ores:", oresFinal);
                }
            }
            else
            {
                Echo("Warning: No LCD contains 'OresDisplay' in the name.");
            }

            //Show ingots on LCDs
            if (ingotsLCD.Count != 0)
            {
                foreach (IMyTextPanel lcd in ingotsLCD)
                {
                    DrawLCD(lcd, "Ingots:", ingotsFinal);
                }
            }
            else
            {
                Echo("Warning: No LCD contains 'IngotsDisplay' in the name.");
            }

            //Show components on LCDs.
            if (componentsLCD.Count != 0)
            {
                foreach (IMyTextPanel lcd in componentsLCD)
                {
                    DrawLCD(lcd, "Components:", componentsFinal);
                }
            }
            else
            {
                Echo("Warning: No LCD contains 'ComponentsDisplay' in the name.");
            }
        }

        public void DrawLCD(IMyTextPanel lcd, string type, Dictionary<string, MyFixedPoint> list)
        {
            Vector2 surfaceSize = lcd.SurfaceSize;
            Vector2 center = surfaceSize / 2f;
            float headerY = surfaceSize.Y * 0.08f;
            float startY = surfaceSize.Y * 0.08f + (surfaceSize.Y * 0.08f * (float)headerSize);
            float rowSpacing = surfaceSize.Y * 0.06f * (float)letterSize;

            lcd.ContentType = ContentType.SCRIPT;
            lcd.Script = string.Empty;
            MySpriteDrawFrame frame = lcd.DrawFrame();

            frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", center, surfaceSize, backgroundColour));
            frame.Add(new MySprite(SpriteType.TEXT, type, new Vector2(surfaceSize.X / 2f, headerY), null, headerColour, "Monospace", TextAlignment.CENTER, (float)headerSize));
            int y = (int)startY;

            foreach (var item in list)
            {
                frame.Add(new MySprite(SpriteType.TEXT, $"-{item.Key}: {(int)item.Value}", new Vector2(10, y), null, lettersColour, "Monospace", TextAlignment.LEFT, (float)letterSize));
                y += (int)rowSpacing;
            }

            frame.Dispose();
        }
    }
}
