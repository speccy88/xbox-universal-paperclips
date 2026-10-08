"""Package save-disabled review scenes from a fresh headless campaign, never personal saves."""
import argparse,json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('campaign_folder');args=p.parse_args()
folder=Path(args.campaign_folder);target=Path(__file__).resolve().parents[1]/'UniversalPaperclipsXbox/Assets/Validation'
state=json.loads((folder/'integrated-pre-takeover.json').read_text(encoding='utf-8'))
state['Delegated']=0 # Explicit review scenario: pause delegated decisions so proposals can be inspected.
(target/'advice.json').write_text(json.dumps(state,separators=(',',':')),encoding='utf-8')
state=json.loads((folder/'integrated-pre-takeover.json').read_text(encoding='utf-8'))
state['Committed']=True;state['Phase']=4;state['PhaseStart']=state['Ticks'];state['CommitBatches']=state['RobotBatches']+state['DelegatedTransactions'];state['LastDisplacementBatch']=state['CommitBatches']
(target/'erosion.json').write_text(json.dumps(state,separators=(',',':')),encoding='utf-8')
(target/'endgame.json').write_bytes((folder/'integrated-campaign.json').read_bytes())
print('Packaged advice (delegation suspended), erosion and ending from the engineering policy.')
