using System;
using KAI.FSA;

namespace Miner49er
{
    /// <summary>
    /// This interface defines the methods on a Miner that are callable by the game framework 
    /// </summary>
    public interface Miner : FSA
    {
        /// <summary>
        /// This method prints a line describing the Status Of the miner's internal variables. 
        /// </summary> 
        void printStatus();

        /// <summary> 
        /// This call returns the total of the number of gold nuggets the miner has in the bank and
        /// in his pockets. It is the "score" for this simple game 
        /// </summary> 
        /// <returns>A wealth value</returns>
        int getCurrentWealth();

        // --- ADDED THESE THREE RULES BELOW ---

        int getThirst();    // Rule: The miner must be able to tell us how thirsty he is
        int getFatigue();   // Rule: The miner must be able to tell us how tired he is
        void increaseGold(int amount); // Rule: The miner must be able to pick up gold
    }
}