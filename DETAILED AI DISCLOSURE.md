## Initial Disclaimer
```
NO AI USAGE WAS INVOLVED IN THE CREATION OF THE APWORLD

ANY LINES MARKED WITH (#) 
INDICATE THAT GENERATED CODE WAS USED AS A REFERENCE WHEN ADDING TO THE CODEBASE
OTHERWISE,THE RESPONSE WAS ONLY USED AS GUIDANCE

ANYTHING NOT MENTIONED HERE HAD NO AI INVOLVEMENT

NO CODE WAS COPIED FROM LLM OUTPUT TO IDE
NO LLM HAD DIRECT ACCESS TO THE CODEBASE AT ANY POINT

I AM PERFECTLY CAPABLE OF EXPLAINING ANY AND ALL CODE IN THIS CODEBASE WITHOUT ASSISTANCE
PLEASE REACH OUT WITH ANY QUESTIONS YOU MIGHT HAVE
```

## Usage
Claude Sonnet5.5 used to
1. Convert small parts of APConsole.cs to support net35 (#)
2. Find which dll the Antialiasing class from UnityStandardAssets.ImageEffects came from (Assembly-CSharp-firstpass)
3. Work out potential causes of the game still pausing on focus loss after setting runInBackground to true.
4. Find the cause of issues with ILRepack causing bounce packets to fail processing (#) (csproj)
5. Find an inverted condition that was breaking deathlink... and a weird problem with double death that was breaking deathlink
6. Figuring out some of the styling weirdness required for the IMGUI module to work over in LevelOverlay.cs (#)