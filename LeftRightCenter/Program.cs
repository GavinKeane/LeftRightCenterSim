Random r = new Random();
const int players = 50;
var coins = new int[players];
var winCounts = new int[players];
var totalGames = 5000000;
var gamesPlayed = 0;
Main();

void Main() {
  Reset(true);
  while (gamesPlayed < totalGames) {
    for (int j = 0; j < players; j++) {
      if (ShouldAttemptFinalTurn(j)) {
        if (AttemptFinalTurn(j)) {
          break;
        }
      } else {
        TakeTurn(j);
      }
    }
  }
  for (int i = 0; i < winCounts.Length; i++) {
    Console.WriteLine($"{winCounts[i]}");
  }
}

bool ShouldAttemptFinalTurn(int player) {
  var a = true;
  for (int i = 0; i < coins.Length && a; i++) {
    if (coins[i] != 0 && i != player) {
      a = false;
    } else if (i == player && coins[i] == 0) {
      a = false;
    }
  }
  return a;
}

bool AttemptFinalTurn(int player) {
  var coinsBefore = coins[player];
  TakeTurn(player);
  if (coins[player] == coinsBefore) {
    Win(player);
    return true;
  }
  if (Array.TrueForAll(coins, c => c == 0)) {
    Reset(false);
    return true;
  }
  return false;
}

void Win(int player) {
  winCounts[player]++;
  Reset(false);
}

void Reset(bool init) {
  for (int i = 0; i < players; i++) {
    coins[i] = 3;
  }
  if (!init) {
    gamesPlayed++;
  }
}

void TakeTurn(int player) {
  var rolls = Math.Min(coins[player], 3);
  var leftIndex = (((player - 1) % players) + players) % players;
  var rightIndex = (((player + 1) % players) + players) % players;
  for (int i = 0; i < rolls; i++) {
    var roll = RollDice();
    switch (roll) {
      case Action.Left:
        coins[leftIndex]++;
        coins[player]--;
        break;
      case Action.Right:
        coins[rightIndex]++;
        coins[player]--;
        break;
      case Action.Center:
        coins[player]--;
        break;
      case Action.Dot: break;
    }
  }
}

Action RollDice() {
  var roll = r.Next(0, 6);
  return roll switch {
    0 => Action.Left,
    1 => Action.Right,
    2 => Action.Center,
    _ => Action.Dot
  };
}

enum Action {
  Dot = 1,
  Left = 2,
  Right = 3,
  Center = 4
}
