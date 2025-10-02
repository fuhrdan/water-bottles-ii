//*****************************************************************************
//** 3100. Water Bottles II                                         leetcode **
//*****************************************************************************
//** Bottles exchanged, a cycle to trace,                                    **
//** Drink one down, another takes place.                                    **
//** Math reveals the count you’ll keep,                                     **
//** A simple trick where numbers run deep.                                  **
//*****************************************************************************

int maxBottlesDrunk(int numBottles, int numExchange) {
    int retnum = numBottles;
    while(numBottles >= numExchange)
    {
        numBottles -= numExchange;
        numExchange++;
        retnum++;
        numBottles++;
//        printf("Bottles = %d, Exchange = %d\n",numBottles,numExchange);
    }
    return retnum;
}