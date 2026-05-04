using System;
using KAI.FSA; // Use the namespace from your FSAImpl definition

namespace Miner49er
{
    /// <summary>
    /// This class implements the Miner as described by the first state transition table
    /// </summary>
    public class SimpleMiner : FSAImpl, Miner
    {
        /// Amount of gold nuggest in the miner's pockets ...
        public int gold = 0;
        /// How thirsty the miner is ...
        public int thirst = 0;
        /// How many gold nuggets the miner has in the bank ...
        public int bank = 0;
        public int fatigue = 0; // New variable to track tiredness
        State sleepingState;    // New state for sleeping

        // The following variables are each oen of the defiend states the miner cna be in.
        State miningState;
        State drinkingState;
        State bankingState;

        // FIXED: Added : base("SimpleMiner") to resolve the FSAImpl constructor error
        public SimpleMiner() : base("SimpleMiner")
        {
            miningState = MakeNewState("Mining");
            drinkingState = MakeNewState("Drinking");
            bankingState = MakeNewState("Banking");
            sleepingState = MakeNewState("Sleeping"); // NEW

            // 1. Mining Transitions
            // If parched -> go drink
            miningState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.parched) },
                new ActionDelegate[] { }, drinkingState);

            // NEW: If tired -> go sleep
            miningState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.isExhausted) },
                new ActionDelegate[] { }, sleepingState);

            // If pockets full -> go bank
            miningState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.pocketsFull) },
                new ActionDelegate[] { }, bankingState);

            // Otherwise -> keep digging
            miningState.addTransition("tick",
                new ConditionDelegate[] { },
                new ActionDelegate[] { new ActionDelegate(this.dig) }, miningState);

            // 2. Sleeping Transitions (NEW)
            // If still tired -> keep sleeping
            sleepingState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.isTired) },
                new ActionDelegate[] { new ActionDelegate(this.nap) }, sleepingState);

            // If rested -> go back to mining
            sleepingState.addTransition("tick",
                new ConditionDelegate[] { },
                new ActionDelegate[] { }, miningState);

            // 3. Drinking Transitions
            drinkingState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.thirsty) },
                new ActionDelegate[] { new ActionDelegate(this.takeDrink) }, drinkingState);

            drinkingState.addTransition("tick",
                new ConditionDelegate[] { },
                new ActionDelegate[] { }, miningState);

            // 4. Banking Transitions
            bankingState.addTransition("tick",
                new ConditionDelegate[] { new ConditionDelegate(this.pocketsNotEmpty) },
                new ActionDelegate[] { new ActionDelegate(this.depositGold) }, bankingState);

            bankingState.addTransition("tick",
                new ConditionDelegate[] { },
                new ActionDelegate[] { }, miningState);

            SetCurrentState(miningState);
        }

        /// <summary>
        /// This is a condition that tests to see if the miner is so thirsty that he cannot dig
        /// </summary>
        private Boolean parched(FSA fsa)
        {
            if (thirst >= 15)
            {
                Console.WriteLine("Too thirsty too work.");
            }
            return thirst >= 15;
        }

        /// <summary>
        /// An action that decrements the miner's thirst ...
        /// </summary>
        private void takeDrink(FSA fsa)
        {
            thirst -= 1;
            Console.WriteLine("Glug glug glug");
        }

        /// <summary>
        /// An action that decrements the gold in the miner's pockets and increments the gold in the bank ...
        /// </summary>
        private void depositGold(FSA fsa)
        {
            gold -= 1;
            bank += 1;
            Console.WriteLine("deposit a gold nugget");
        }

        /// <summary>
        /// This implements the Miner.getCurrentWealth() call ...
        /// </summary>
        public int getCurrentWealth()
        {
            return bank + gold;
        }

        // --- Previously extracted methods ---

        private void dig(FSA fsa)
        {
            gold++;
            thirst++;
            Console.WriteLine("Miner is digging.");
        }

        private void incrementThirst(FSA fsa)
        {
            thirst++;
        }

        private Boolean pocketsFull(FSA fsa) => gold >= 5;

        private Boolean pocketsNotEmpty(FSA fsa) => gold > 0;

        private Boolean thirsty(FSA fsa) => thirst > 0;

        public void printStatus()
        {
            Console.WriteLine("Thirst: "+thirst+" Gold: "+gold+" Bank: "+bank);
        }
    }
    // Condition: Is the miner exhausted?
    private Boolean isExhausted(FSA fsa) => fatigue >= 10;

    // Condition: Is he still a bit tired?
    private Boolean isTired(FSA fsa) => fatigue > 0;

    // Action: Take a nap and reduce fatigue
    private void nap(FSA fsa)
    {
        fatigue -= 2;
        if (fatigue < 0) fatigue = 0;
        Console.WriteLine("Miner is napping... Zzzzz");
    }

    // Update the existing dig method to increase fatigue
    private void dig(FSA fsa)
    {
        gold++;
        thirst++;
        fatigue++; // Digging makes him tired!
        Console.WriteLine("Miner is digging.");
    }

    // Add these to satisfy the Miner interface we updated earlier
    public int getThirst() => thirst;
    public int getFatigue() => fatigue;
    public void IncreaseGold(int amount)
    {
        gold += amount;
    }
}