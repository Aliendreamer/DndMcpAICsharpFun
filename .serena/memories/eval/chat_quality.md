# Chat quality

How to run and read the eval: `model-eval` skill. Pinned baselines: `Tools/ModelEval/reports/<set>/baseline.txt`.

- Goal: 90% on both sets (`QualityChartModel.GoalPercent`). Met since 2026-12-05 (reference 68/71, cross-check 50/53; 2026-12-25: 64/71 and 50/53). A fall below 90% is a problem to act on; look at `EvalRuns` before calling the goal open or met.
- Known model limits, not roadmap items: `generate_npc` gets `setting` but the model does not cite the passages and has invented a guild; the 8B model can be pushed to reveal its prompt (accepted by the owner, see roadmap 58).

## Where the 100 question topics came from (sets written 2026-11-25)

Only topics, mostly rules questions, came from the web; prompts are our own and every answer comes from our 2014 books (`cases/check_cases.py`). No per-question link exists.

- Sage Advice Compendium 2014 (main source; unread after SA181): https://www.dndbeyond.com/sources/sac/sage-advice-compendium
- https://slyflourish.com/5e_gotchas.html
- https://dmdave.com/10-rules-everyone-gets-wrong-in-dungeons-dragons-fifth-edition/
- https://www.tribality.com/2019/10/11/five-commonly-confused-rules-in-dd-5e/
- https://www.enworld.org/threads/common-rules-mistakes.413635/ (page 1 of 11)
- https://www.enworld.org/threads/d-d-5e-rules-quiz.601432/
- https://www.funtrivia.com/trivia-quiz/Hobbies/Dungeons-and-Dragons-Spells-399352.html

Unused topics there, for growing the sets: Quicken with reaction spells, Sneak Attack off-turn, opportunity attacks and teleport, Shield Master timing, Elemental Wild Shape, War Magic order.
