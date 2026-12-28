/* Generated from the two public table files for offline use. */
(function(env){
'use strict'
const plates=[
 {
  "id": 1,
  "name": "朝日",
  "w": 3,
  "h": 3,
  "pins": [
   "00D"
  ],
  "goal": [
   "R..",
   ".X.",
   "BB."
  ],
  "start": [
   ".R.",
   "X..",
   "BB."
  ]
 },
 {
  "id": 2,
  "name": "鸥足",
  "w": 3,
  "h": 3,
  "pins": [
   "00D",
   "11D"
  ],
  "goal": [
   "R.B",
   ".X.",
   "B.R"
  ],
  "start": [
   "..B",
   "R.X",
   "BR."
  ]
 },
 {
  "id": 3,
  "name": "泊岸",
  "w": 3,
  "h": 3,
  "pins": [
   "00D",
   "10D",
   "11D"
  ],
  "goal": [
   ".R.",
   "XBX",
   ".B."
  ],
  "start": [
   "B.R",
   "BXB",
   ".R."
  ]
 },
 {
  "id": 4,
  "name": "花窗",
  "w": 3,
  "h": 3,
  "pins": [
   "00D",
   "01D",
   "10D",
   "11D"
  ],
  "goal": [
   "B.R",
   ".X.",
   "R.B"
  ],
  "start": [
   "RB.",
   ".B.",
   ".XR"
  ]
 },
 {
  "id": 5,
  "name": "汐声",
  "w": 3,
  "h": 3,
  "pins": [
   "00D",
   "10D",
   "01D",
   "11D"
  ],
  "goal": [
   ".R.",
   "BXB",
   "R.B"
  ],
  "start": [
   "X..",
   ".B.",
   "BXR"
  ]
 },
 {
  "id": 6,
  "name": "分水",
  "w": 3,
  "h": 3,
  "pins": [
   "00R",
   "11B",
   "10D",
   "01D"
  ],
  "goal": [
   "R.R",
   ".X.",
   "B.B"
  ],
  "start": [
   ".R.",
   ".BR",
   "XB."
  ]
 },
 {
  "id": 7,
  "name": "落帆",
  "w": 4,
  "h": 3,
  "pins": [
   "00D",
   "10R",
   "20D",
   "11B"
  ],
  "goal": [
   "..R.",
   ".RX.",
   "BBXB"
  ],
  "start": [
   "B.R.",
   "B.RR",
   "BBRB"
  ]
 },
 {
  "id": 8,
  "name": "信标",
  "w": 4,
  "h": 3,
  "pins": [
   "00D",
   "20B",
   "11D",
   "21R",
   "01B"
  ],
  "goal": [
   "R..R",
   ".XX.",
   "BBBB"
  ],
  "start": [
   "BR.X",
   "R.B.",
   "BBRB"
  ]
 },
 {
  "id": 9,
  "name": "两湾",
  "w": 4,
  "h": 3,
  "pins": [
   "00R",
   "20D",
   "10B",
   "01D",
   "21R"
  ],
  "goal": [
   ".RR.",
   "X..X",
   "BBBB"
  ],
  "start": [
   ".B..",
   "B.RR",
   "XXBB"
  ]
 },
 {
  "id": 10,
  "name": "潮汀",
  "w": 4,
  "h": 3,
  "pins": [
   "00B",
   "20D",
   "11D",
   "01R",
   "21D"
  ],
  "goal": [
   "..RR",
   ".RX.",
   "BXBB"
  ],
  "start": [
   "B..R",
   ".BXR",
   "BR.X"
  ]
 },
 {
  "id": 11,
  "name": "返照",
  "w": 4,
  "h": 4,
  "pins": [
   "00D",
   "20D",
   "11D",
   "02D",
   "22D"
  ],
  "goal": [
   ".RR.",
   "RXXR",
   ".BB.",
   "BXBB"
  ],
  "start": [
   "RR.R",
   "BR..",
   "XBXB",
   "BB.X"
  ]
 },
 {
  "id": 12,
  "name": "盐花",
  "w": 4,
  "h": 4,
  "pins": [
   "00B",
   "20D",
   "11D",
   "02D",
   "22R"
  ],
  "goal": [
   "R..R",
   ".BX.",
   ".XB.",
   "R..R"
  ],
  "start": [
   "R.R.",
   ".B.X",
   "RBB.",
   ".R.R"
  ]
 },
 {
  "id": 13,
  "name": "渡鸟",
  "w": 4,
  "h": 4,
  "pins": [
   "00D",
   "20D",
   "11D",
   "02B",
   "22D"
  ],
  "goal": [
   ".R..",
   "..R.",
   "BXXB",
   ".BB."
  ],
  "start": [
   "B...",
   "RBXR",
   ".BR.",
   "B.B."
  ]
 },
 {
  "id": 14,
  "name": "灯塔",
  "w": 4,
  "h": 4,
  "pins": [
   "00D",
   "20R",
   "11D",
   "02D",
   "22D"
  ],
  "goal": [
   "..R.",
   ".RX.",
   ".RR.",
   "BXBB"
  ],
  "start": [
   ".R..",
   "BB..",
   "XR..",
   "XRX."
  ]
 },
 {
  "id": 15,
  "name": "星盘",
  "w": 4,
  "h": 4,
  "pins": [
   "00D",
   "20D",
   "11D",
   "02D",
   "22D"
  ],
  "goal": [
   "RBBR",
   "B..B",
   "X..X",
   "RBBR"
  ],
  "start": [
   ".XBX",
   "R.BB",
   "BRBR",
   ".R.B"
  ]
 },
 {
  "id": 16,
  "name": "双桨",
  "w": 4,
  "h": 4,
  "pins": [
   "00D+22D",
   "20D",
   "11D",
   "02D",
   "21B"
  ],
  "goal": [
   ".R.R",
   "R.R.",
   ".BB.",
   "BXXB"
  ],
  "start": [
   "R..X",
   "BR.R",
   "BB..",
   ".XBR"
  ]
 },
 {
  "id": 17,
  "name": "寄远",
  "w": 4,
  "h": 4,
  "pins": [
   "20R+02B",
   "00D",
   "11D",
   "22D",
   "12D"
  ],
  "goal": [
   "R..B",
   ".XX.",
   ".XX.",
   "B..R"
  ],
  "start": [
   ".R.B",
   "RBBR",
   ".XRB",
   ".X.."
  ]
 },
 {
  "id": 18,
  "name": "归潮",
  "w": 4,
  "h": 4,
  "pins": [
   "00D+22D",
   "20D+02D",
   "11D",
   "10B",
   "12R"
  ],
  "goal": [
   ".RR.",
   ".XX.",
   "B..B",
   "BBBB"
  ],
  "start": [
   ".B.B",
   "BRBR",
   "BX..",
   "XB.."
  ]
 },
 {
  "id": 19,
  "name": "霞门",
  "w": 4,
  "h": 4,
  "pins": [
   "00D+22D",
   "20D+02D",
   "11D",
   "10R",
   "12B"
  ],
  "goal": [
   "RXBR",
   "R..R",
   "B..B",
   "BXXB"
  ],
  "start": [
   "XRB.",
   "..X.",
   "RRBB",
   "X.XB"
  ]
 },
 {
  "id": 20,
  "name": "海上月",
  "w": 4,
  "h": 4,
  "pins": [
   "00D+22D",
   "20D+02D",
   "11D",
   "01R",
   "21B"
  ],
  "goal": [
   ".RR.",
   "RXXR",
   ".BB.",
   "BXBB"
  ],
  "start": [
   "BBXB",
   "RR..",
   "BRBX",
   ".BRR"
  ]
 }
]
const paths=["1","12","132","4132","43214","42314","141234","1532234","34114325","522531132","355343231","2353435322","34353531132","343231343435","4311313223534","443233431325","4431323113151","13143132253134","151323322341531","1413143142413235"]
const book={plates,paths}
if(typeof module==='object'&&module.exports)module.exports=book
else env.TideBook=book
})(globalThis)
