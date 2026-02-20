#ifndef HEADER_GSOUTCOMEGENERATOR_H
#define HEADER_GSOUTCOMEGENERATOR_H

/**
	@brief Defined in the document "Outcome Generator API" section 3.2
*/
struct StandardInput
{
	int genConfigId;
	unsigned denom;
	unsigned wagerAmount;
	unsigned currentBalance;
};

/**
	@brief Defined in the document "Outcome Generator API" section 3.2
*/
struct StandardOutput
{
	int maxAward;
	unsigned balanceAfter;
	unsigned denom;
	unsigned totalWon;
	long long txnId;
	unsigned wager;
};

/**
	@brief Defined in the document "Outcome Generator API" section 3.4
*/
struct RNGSeeds
{
	double seed1;
	double seed2;
	double seed3;
	double seed4;
	double seed5;
	double seed6;
};

typedef int (*initOutcomeGenerator_funcp)(int genConfigId, const char *themeId, const char *payoutId, void *gameInstanceState,
                                 int gameInstanceStateLength);

typedef const char * (*getVersion_funcp)(void);

typedef int (*getCentralOutcome_funcp)(long long txnId,
                                       struct StandardInput * inp,
                                       void *gamePlayInfo, int gamePlayInfoLength,
                                       void *prevGameInstState, int prevGameInstStateLength,
                                       void *newGameInstState, int *newGameInstStateLength,
                                       void *prevGameState, int prevGameStateLength,
                                       void *newGameState, int *newGameStateLength,
                                       struct StandardOutput * out, void **outcome, int *outcomeLength);

typedef int (*getCentralOutcomeWithText_funcp)( long long txnId,
                                                struct StandardInput * inp,
                                                void *gamePlayInfo, int gamePlayInfoLength,
                                                void *prevGameInstState, int prevGameInstStateLength,
                                                void *newGameInstState, int *newGameInstStateLength,
                                                void *prevGameState, int prevGameStateLength,
                                                void *newGameState, int *newGameStateLength,
                                                struct StandardOutput * out, void **outcome, int *outcomeLength,
												void *    commitResponse,		// the data the game committed after this outcome was played
												int       commitResponseLength,												
                                                int    textOutcomeFormat,    // (0-XML, 1- text; for now text will be the only format supported)
                                                int*   textOutcomeLength,    // IN - text outcome buffer size, OUT - text outcome buffer size 
                                                                    //        if NULL ignore textOutcomeFormat 
                                                                    //        and do not provide outcome in textOutcomeBuffer
                                                char **   textOutcomeBuffer);


typedef int (*getRNGSeeds_funcp)(int genConfigId, struct RNGSeeds *seeds);
typedef int (*reseedRNG_funcp)(int genConfigId,struct RNGSeeds* seeds);

typedef int (*deInitOutcomeGenerator_funcp) (int genConfigId, const char *themeId);

#endif
