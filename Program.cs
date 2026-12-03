namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string waypoints = "yvrybrryrbobrovvbrbrvovooyvrvrbbbvybborrbrbbbrryoyorbrbybrbvbvbrobrobrvoorbrvyvvvboboborvvvrryrobyovvobbyyyrorryvyvoyovybbrvrvvbyvroyrvvobvobvoyyrrvbooobbvovbvbboroobbvbbvvbryybrooybrvryobroboovrvvrbobbryrobvobbborrovyvvvbrrrybrvvvyrovvvvoororvoobbbbbyvooyvvovvooroovvvrybbvvrrbyvrooororboyyrvooyvboorvobbbbobrrrbvobvvbrvvvorrrvobvyovvvbyrrovbbboroovrroovoyrrrrvooybrbybrbbvboooobvvobyvyrrrbvbobbrybovbbvbvoobbvbrrvbyvobbbboorrvyorvvvvobrrvroovrrrrrbbobbvyrbvvrrvoorvrvrovobybvrbbvbbyvrvbrrbbyooroybbboorrrvbvbvoybyvbbyborrvvrbboyvrrvrbbvybrbvbyvybyybvbrbrvrbyrbrobobrbrovbvvvyvbyobrvobvrvryryvvrbvyrobbovbovryooroybbbvvvbbbbrvybbbrrorvvorrbobyybbrovyvrbbbrorvvyvvvvrrobyvrvbyvbbbrroorvvbvvvbbrrbyrrrbvbvrbrybroboobrrvbbvbrobyrbvbbbvbbybborrvbrrryyrrvbvybyorbbvoyrbyboobrbybroobbvbbbobbybovoooroovvvobyrovrybryovrryyorrbbbrbbyrrrroorrvvbovvvorbbyroybvrrobyvroyoyyrryrorrrbvvbyvobbbovbybyrvrryrvvbobbyobyybroyvvrrvrvboyvorvyyoboobryvbobbbrvbvyvrvyvb";
            char[] waypoint = waypoints.ToCharArray();

            Dictionary<int, char> values = new Dictionary<int, char>();
            values.Add(0, 'r' );
            values.Add(1, 'o');
            values.Add(2, 'y');
            values.Add(3, 'g');
            values.Add(4, 'b');
            values.Add(5, 'v');

            int count = values.First(x => x.Value == waypoint[0]).Key;

            if (count == 0)
            {
                count = 6;
            }
            Console.WriteLine(count);

            for (int i = 0; i <= waypoints.Count() - 2; i++)
            {
                int first = values.First(x => x.Value == waypoint[i]).Key;
                int second = values.First(x => x.Value == waypoint[i+1]).Key;

                int difference = (second - first);

                if (difference == 0)
                {
                    count += 6;
                }
                else if (difference < 0)
                {
                    count += difference + 6;
                }
                else
                {
                    count += difference;
                }
                Console.WriteLine(count);
            }
        }
    }
}
