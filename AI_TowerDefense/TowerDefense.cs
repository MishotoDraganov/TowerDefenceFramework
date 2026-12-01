using AI_Strategy;
using GameFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Threading;
using static System.Net.Mime.MediaTypeNames;

namespace AI_TowerDefense
{
    /*
     * Automatically called by the game play. Forbidden to use as part of
     * the assignment.
     * 
     * represents the TowerDefense game, maintains the game loop and outputs
     * the game state.
     * 
     */
    public class TowerDefense
    {
        public static bool DISPLAY_LOG_MESSAGES = true;
        public static int NORMAL_SPEED_MS = 0;
        public static int FAST_SPEED_MS = 0;

        private bool fastSpeedActivated = false;

        private readonly Player _playerA;
        private readonly Player _playerB;

        private readonly PlayerLane _lane1;
        private readonly PlayerLane _lane2;

        private readonly AbstractStrategy _playerAStrategy;
        private readonly AbstractStrategy _playerBStrategy;


        private int turns = 0;
        

        private static TowerDefense instance = null;

        /*
         * Automatically called by the game play. Forbidden to use as part of
         * the assignment.
         * 
         * creates a new TowerDefense.
         */



        /// <summary>
        /// Drago Additions
        /// </summary>
        public readonly GeneticAlgoStrategy PlayerAGenStrategy, PlayerBGenStrategy;
        public readonly Player PlayerA, PlayerB;

        public TowerDefense(Genes newGenesA, Genes newGenesB)
        {
            _lane1 = new PlayerLane();
            _lane2 = new PlayerLane();

            _playerA = new Player("O", _lane1, _lane2);
            _playerB = new Player("H", _lane2, _lane1);

            // here you replace the selected strategy with your strategy class(es).
            // Your strategy should at least be able to beat random!

            PlayerAGenStrategy = new GeneticAlgoStrategy(_playerA, newGenesA);
            PlayerBGenStrategy = new GeneticAlgoStrategy(_playerB, newGenesB);


            _playerAStrategy = PlayerAGenStrategy;
            _playerBStrategy = PlayerBGenStrategy;

            PlayerA = _playerA;
            PlayerB = _playerB;

            instance = this;
        }



        public TowerDefense()
        {
            _lane1 = new PlayerLane();
            _lane2 = new PlayerLane();
            
            _playerA = new Player("O", _lane1, _lane2);
            _playerB = new Player("H", _lane2, _lane1);

            // here you replace the selected strategy with your strategy class(es).
            // Your strategy should at least be able to beat random!

            PlayerAGenStrategy = new GeneticAlgoStrategy(_playerA);
            PlayerBGenStrategy = new GeneticAlgoStrategy(_playerB);


            _playerAStrategy = PlayerAGenStrategy;
            _playerBStrategy = PlayerBGenStrategy;

            PlayerA = _playerA;
            PlayerB = _playerB;

            instance = this;
        }

        public static TowerDefense Instance => instance ??= new TowerDefense();

        public int Turns { get => turns; }

        /*
         * prints the current game state.
         */
        private void PrintLanes()
        {
            
             Console.SetCursorPosition(0, 0);
             Console.Write("Turns: " + turns + "");

             ConsoleColor defaultColor = Console.ForegroundColor;
             Console.SetCursorPosition(0, 2);

             string clearSpaces = "                    ";

             Console.ForegroundColor = ConsoleColor.Yellow;
             Console.WriteLine("Player A");
             Console.ForegroundColor = defaultColor;

             Console.WriteLine("Score: " + _playerA.Score + clearSpaces);
             Console.WriteLine("Gold:  " + _playerA.Gold + clearSpaces);

             Console.SetCursorPosition(35, 2);

             Console.ForegroundColor = ConsoleColor.Yellow;
             Console.WriteLine("Player B");
             Console.ForegroundColor = defaultColor;

             Console.SetCursorPosition(35, 3);
             Console.WriteLine("Score: " + _playerB.Score + clearSpaces);

             Console.SetCursorPosition(35, 4);
             Console.WriteLine("Gold:  " + _playerB.Gold + clearSpaces);
             Console.WriteLine("");

                        for (int y = 0; y < PlayerLane.HEIGHT; y++)
                        {
                            for (int x = 0; x < PlayerLane.WIDTH; x++)
                            {
                                _lane1.GetCellAt(x, y).PrintCell();
                            }
                            Console.Write("| +++ ");
                            for (int x = 0; x < PlayerLane.WIDTH; x++)
                            {
                                _lane2.GetCellAt(x, PlayerLane.HEIGHT - y - 1).PrintCell();
                            }
                            Console.WriteLine("|");
                        }
                 
        }


        /*
         * Automatically called by the game play. Forbidden to use as part of
         * the assignment.
         */

        private int maxTurns = 1000;
        public void RunGame()
        {

            while (turns < maxTurns)
            {

                if (Console.KeyAvailable && Console.ReadKey().Key == ConsoleKey.Enter)
                {
                    this.fastSpeedActivated = !this.fastSpeedActivated;
                }

                turns++;
                _playerAStrategy.DeployTowers();
                _playerBStrategy.DeployTowers();
                _playerAStrategy.DeploySoldiers();
                _playerBStrategy.DeploySoldiers();

                if (!Settings.RunGeneticSelectionOrJustPlaying) PrintLanes();
                //Thread.Sleep(this.fastSpeedActivated ? FAST_SPEED_MS : NORMAL_SPEED_MS);

                _lane1.SoldierAction();
                _lane2.SoldierAction();
                _lane1.TowerAction();
                _lane2.TowerAction();

                _playerA.Earn();
                _playerB.Earn();

                if (!Settings.RunGeneticSelectionOrJustPlaying) PrintLanes();

                if (!Settings.RunGeneticSelectionOrJustPlaying) DebugLogger.RenderCache();
            }          


            turns = 0;
        }




        /*
         * called by the game play environment. Forbidden to use directly.
         */
        public List<Soldier> SortedSoldierArray(PlayerLane lane, List<Soldier> unsortedList)
        {
            if (_playerA.EnemyLane == lane)
            {
                return _playerAStrategy.SortedSoldierArray(unsortedList);
            }
            if (_playerB.EnemyLane == lane)
            {
                return _playerBStrategy.SortedSoldierArray(unsortedList);
            }
            return unsortedList;
        }

        public List<Tower> SortedTowerArray(PlayerLane lane, List<Tower> unsortedList)

        {

            if (_playerA.EnemyLane == lane)
            {
                return _playerAStrategy.SortedTowerArray(unsortedList);
            }

            if (_playerB.EnemyLane == lane)
            {
                return _playerBStrategy.SortedTowerArray(unsortedList);
            }
            return unsortedList;
        }
    }
}
