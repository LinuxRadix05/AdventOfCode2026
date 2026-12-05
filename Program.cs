namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] barcodes = File.ReadAllLines(@"..\..\..\Data.txt");

            int count = 0;

            //each Barcode
            foreach (string barcode in barcodes)
            {
                string sequence = "";
                string sequenceCheck = "";
                string compare = "";
                bool last = false;

                // add 1 char to the Sequence
                for (int i = 1; i <= barcode.Length; i++)
                {
                    if (last)
                    {
                        break;
                    }
                    sequence += barcode[i-1];
                    sequenceCheck = sequence;

                    //check if the sequence match
                    for (int j = 0; j < barcode.Length; j += i)
                    {
                        last = false;

                        if (j+i < barcode.Length)
                        {
                            compare = barcode.Substring(j, i);
                        }
                        else
                        {
                            compare = barcode.Substring(j, barcode.Length - j);
                            sequenceCheck = sequenceCheck.Substring(0,barcode.Length - j);
                            last = true;
                        }
                        
                        if (sequenceCheck != compare)
                        {
                            bool dontMatch = false;
                            
                            // try to set ? to letters so the next rount v cant be b
                            for (int k = 0; k < compare.Length; k++)
                            {
                                if (sequenceCheck[k] ==  compare[k])
                                {
                                    continue;
                                }
                                else if (compare[k] == '?')
                                {
                                    continue;
                                }
                                else if (sequenceCheck[k] == '?')
                                {
                                    System.Text.StringBuilder strBuilder = new System.Text.StringBuilder(sequenceCheck);
                                    strBuilder[k] = compare[k];
                                    sequenceCheck = strBuilder.ToString();
                                }
                                else
                                {
                                    dontMatch = true;
                                    break;
                                }
                            }
                            if (dontMatch)
                            {
                                last = false;
                                break;
                            }
                        }
                        if(last)
                        {
                            count += sequence.Length;
                            break;
                        }
                    }
                }
            }
            Console.WriteLine(count);
        }
    }
}
