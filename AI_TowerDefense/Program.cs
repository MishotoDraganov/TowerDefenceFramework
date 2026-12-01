using AI_Strategy;
using GameFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AI_TowerDefense
{
    public class GenesWonGamesPair
    {
        public Genes Genes =  new Genes();
        public int GamesWonThisRound = 0;
        public string Name = Guid.NewGuid().ToString("N").Substring(0, 8);

        public GenesWonGamesPair()
        {
            Genes = new Genes();
            GamesWonThisRound = 0;
            Name = Guid.NewGuid().ToString("N").Substring(0, 8);
        }
        public GenesWonGamesPair(Genes genes)
        {
            Genes = genes;
            GamesWonThisRound = 0;
            Name = Guid.NewGuid().ToString("N").Substring(0, 8);
        }
    }

    public class SelectionParameters
    {
        public  int contestants = 12;//max amount of contestants
        public  float killLastPercentOfContestants = 0.5f; //kill this percent of lowest scoring contestants
        public  float duplicateTopPercentOfContestants = 0.3f; //duplicate and mutate this amount of highest scoring contestants
        public float mutationSwing = 1.1f;
        public  int populationRounds = 200; //amount of tournament rounds

        public enum Mode
        {
            EveryoneVSEveryone,
            Tournament
        }
        public Mode mode;

        public SelectionParameters(int contestants, float killPercent, float duplicatePercent, float mutationSwing, int populationRounds, Mode mode)
        {
            this.contestants = contestants;
            this.killLastPercentOfContestants = killPercent;
            this.duplicateTopPercentOfContestants = duplicatePercent;
            this.mutationSwing = mutationSwing;
            this.populationRounds = populationRounds;
            this.mode = mode;

        }
    }

    //adjustable variables to easily switch between testing and playing(showing gameplay of agents)
    public static class Settings
    {
        //types of selection
        static SelectionParameters regularSelection = new SelectionParameters(10, 0.5f, 0.2f, 0.05f, 20, SelectionParameters.Mode.EveryoneVSEveryone);
        static SelectionParameters highRandomnessContestants = new SelectionParameters(20, 0.9f, 0.1f, 0.1f, 50, SelectionParameters.Mode.Tournament);




        public static bool RunGeneticSelectionOrJustPlaying = false; //first true(bare bones, no printing), second false(printing gamestates)
        public static SelectionParameters UsedSelection = highRandomnessContestants;
    }





    class Program
    {
        private static bool firstPopulationRound = true; //dont touch
        private static List<GenesWonGamesPair> genePairs = new List<GenesWonGamesPair>();









        static void Main(string[] args)
        {
            if(Settings.RunGeneticSelectionOrJustPlaying)
                RunMultigameSetup();
            else
            {
                TowerDefense towerDefense = TowerDefense.Instance;
                towerDefense.RunGame();
            }
        }

        private static void PopulateKillMutate()
        {
            SelectionParameters selection = Settings.UsedSelection;


            if (!firstPopulationRound)
            {
                //genetic culling, mutation
                genePairs = genePairs
                    .OrderByDescending(pair => pair.GamesWonThisRound)
                    .ToList();

                //remove last scoring contestants
                if(genePairs.Count - (int)(selection.killLastPercentOfContestants) > 1)
                    genePairs.RemoveRange(genePairs.Count - (int)(selection.killLastPercentOfContestants * (float)selection.contestants), (int)(selection.killLastPercentOfContestants * (float)selection.contestants));

                //reset won rounds
                for (int i = 0; i < genePairs.Count; i++)
                    genePairs[i].GamesWonThisRound = 0;

                //replicate top contestants
                for (int i = 0; i < (int)(selection.duplicateTopPercentOfContestants * selection.contestants); i++)
                {
                    genePairs.Add(new GenesWonGamesPair(genePairs[i].Genes));
                    genePairs[i].Genes.Mutate(selection.mutationSwing);
                }

            }

            //add new random ones ones to fill up the quota
            for (int i = genePairs.Count; i < selection.contestants; i++)
                genePairs.Add(new GenesWonGamesPair());


            firstPopulationRound = false;
        }

        private static void RunMultigameSetup()
        {

            SelectionParameters selection = Settings.UsedSelection;

            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.9152873f, 0.006818f, 0.0746445f), 31, 48, 0, 0, 0, 0.7851682f, 2.349797f, 7.212685f, 4.202294f)));

            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.8416823f, 0f, 0.1583177f), 40, 5, 0, 0, 0, 9.97f, 5.85f, 7.14f, 0.82f)));

            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.2568808f, 0.3577982f, 0.3853211f), 53, 24, 0, 0, 0, 9.97f, 5.85f, 7.14f, 0.82f)));


            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.4107143f, 0.3169643f, 0.2723214f), 20, 74, 0, 0, 0, 3.5f, 5.57f, 7.73f, 6.52f)));

            /*
            //again
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.8522508f, 0f, 0.1477492f), 24, 15, 0, 0, 0, 0, 0, 0, 0)));

            //again taking top 3
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.1533135f, 0.2769535f, 0.569733f), 4, 78, 0, 0, 0, 10.7844f, 2.5134f, 3.838f, 2.7306f)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.4565037f, 0.1709761f, 0.3725203f), 32, 5, 0, 0, 0, 4.789147f, 6.821585f, 7.339641f, 7.02309f)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.4565037f, 0.1709761f, 0.3725203f), 32, 5, 0, 0, 0, 4.789147f, 6.821585f, 7.339641f, 7.02309f)));

            //last
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.856281f, 0f, 0.143719f), 45, 152, 0.0f, 0.0f, 0.0f, 0.84f, 0.57f, 0.36f, 0.0f)));

            //manually evolved
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.682243f, 0.2429906f, 0.07476635f), 81, 50,0.0f, 0.0f, 0.0f,0.84f, 0.57f, 0.36f, 0.0f)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.9172621f, 0.0f, 0.08273788f), 49, 100,1.0f, 1.0f, 1.0f, 0.0f, 0f, 0f, 0.0f)));


            */



            /*
            //newest
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(-1.264861E-08f, 1.0f, 0.0f), 0, 0, 0, 0, 0, -99999999, 9999999, 999999999, 0)));

            //newest one (tournament rounds winner)
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(-2.548562E-05f, 1.000027f, -1.976217E-06f), 881852416, -536870912, 0, 0, 0, 3.966575E+33f, -1.063821E+36f, -1.360276E+37f, 0)));


            //newest ones
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.5816327f, 0.03061225f, 0.3877551f), 74, 12, 0, 0, 0, 0.04f, 0.92f, 0.29f, 0)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.1333333f, 0.05714285f, 0.8095238f), 94, 27, 0, 0, 0, 0.29f, 0.17f, 0.33f, 0)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.7209848f, 0.2960141f, -0.01699883f), 16524, 6045, 0, 0, 0, 104f, 104.22f, 26.68f, 0)));

            // introduce last round winners
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0f, 0.5333333f, 0.4666666f), 49, 77, 0, 0, 0, 0.65f, 0.89f, 0.49f, 0)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.4466667f, 0.2f, 0.3533333f), 39, 92, 0, 0, 0, 0.57f, 0.99f, 0.57f, 0)));
            genePairs.Add(new GenesWonGamesPair(new Genes(new Vector3(0.4358974f, 0.1282051f, 0.4358974f), 51, 26, 0, 0, 0, 0.76f, 0.17f, 0.08f, 0)));

            */



            for (int rounds = 0; rounds < selection.populationRounds; rounds++)
            {
                int gamesRan = 0;

                PopulateKillMutate();


                if (selection.mode == SelectionParameters.Mode.EveryoneVSEveryone)
                {
                    for (int i = 0; i < selection.contestants; i++)
                        for (int j = i; j < selection.contestants; j++)
                        {
                            {
                                TowerDefense towerDefense = new TowerDefense(genePairs[i].Genes, genePairs[j].Genes);
                                towerDefense.RunGame();

                                KeepWonGamesAfterFight(gamesRan,
                                    towerDefense.PlayerA, towerDefense.PlayerB,
                                    genePairs[i], genePairs[j]);

                                gamesRan++;

                            }
                        }
                }



                if(selection.mode == SelectionParameters.Mode.Tournament)
                {
                    List<GenesWonGamesPair> remaining = RandomizeList(genePairs);   


                    while (remaining.Count > 1)
                    {
                        List<GenesWonGamesPair> winners = new List<GenesWonGamesPair>();

                        for (int i = 0; i < remaining.Count; i += 2)
                        {
                            TowerDefense towerDefense = new TowerDefense(genePairs[i].Genes, genePairs[i+1].Genes);
                            towerDefense.RunGame();

                            if (towerDefense.PlayerA.Score > towerDefense.PlayerB.Score)
                                winners.Add(genePairs[i]);
                            else
                                winners.Add(genePairs[i + 1]);
                        }

                        remaining = winners;
                    }

                    genePairs = remaining;//just last remains
                }


                PrintScoresOrdered();
            }
        }

        private static void PrintScoresOrdered()
        {
            genePairs = genePairs
                .OrderByDescending(pair => pair.GamesWonThisRound)
                .ToList();



            string parentFolder = System.IO.Directory.GetParent(System.IO.Directory.GetParent(Directory.GetCurrentDirectory()).FullName).FullName;
            string address = System.IO.Path.Combine(parentFolder, "Game_End_Info.txt");

            StreamWriter sw = new StreamWriter(address, true);
            using (sw)
            {
                sw.WriteLine("~~~ new round ~~~");

                foreach (GenesWonGamesPair pair in genePairs)
                    sw.WriteLine("NAME: " + pair.Name + "   WON: " + pair.GamesWonThisRound + "   Gene: " + pair.Genes.ToString());
                
            }


            sw.Close();        
        }
        private static void KeepWonGamesAfterFight(int gameNumber, Player playerA, Player playerB, GenesWonGamesPair pairA, GenesWonGamesPair pairB)
        {
            //record games won
            if (playerA.Score > playerB.Score)
                pairA.GamesWonThisRound++;
            else if (playerB.Score > playerA.Score)
                pairB.GamesWonThisRound++;

            DebugLogger.RenderCache();
            DebugLogger.Log(gameNumber + " " + playerA.Gold + " " + playerB.Gold + " " + playerA.Score + " " + playerB.Score);
        }

        private static List<GenesWonGamesPair> RandomizeList(List<GenesWonGamesPair> list)
        {
            Random random = new Random();

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                var temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }

            return list;
        }
    }
}
