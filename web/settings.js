export default {
  "controls": [
    {
      "name": "scenario",
      "label": "Calendar",
      "value": "spring",
      "options": [
        [
          "spring",
          "New York spring"
        ],
        [
          "fall",
          "New York fall"
        ],
        [
          "europe",
          "Berlin spring"
        ]
      ]
    },
    {
      "name": "policy",
      "label": "Clock policy",
      "value": "advance",
      "options": [
        [
          "advance",
          "Advance gaps · later overlaps"
        ],
        [
          "skip",
          "Skip gaps · earlier overlaps"
        ]
      ]
    },
    {
      "name": "wall",
      "label": "Local time",
      "type": "time",
      "value": "02:30"
    }
  ],
  "view": "wide",
  "chart": "bars",
  "download": "calendar-occurrences"
};
